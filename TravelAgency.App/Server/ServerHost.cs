using System.IO;
using System.Net;
using System.Net.Sockets;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using TravelAgency.App.Server.Auth;
using TravelAgency.App.Server.Data;
using TravelAgency.App.Server.Endpoints;
using TravelAgency.App.Server.Services;
using TravelAgency.Shared.Json;

namespace TravelAgency.App.Server;

/// <summary>
/// Starts / stops the embedded server (Kestrel) inside the AGENCY instance.
/// Member 3 calls ServerHost.StartAsync(port) from the login screen when the agency signs in.
/// </summary>
public static class ServerHost
{
    private static WebApplication? _app;

    public static bool IsRunning => _app != null;

    /// <summary>Folder for the database and the generated PDFs (next to the exe, not in Git).</summary>
    public static string DataFolder { get; } = Path.Combine(AppContext.BaseDirectory, "data");
    public static string PdfFolder => Path.Combine(DataFolder, "pdfs");
    public static string DatabasePath => Path.Combine(DataFolder, "travelagency.db");

    /// <summary>Throws InvalidOperationException with a friendly message if the server cannot start.</summary>
    public static async Task StartAsync(int port)
    {
        if (_app != null) return;

        Directory.CreateDirectory(DataFolder);
        Directory.CreateDirectory(PdfFolder);

        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Any, port));   // reachable from the LAN

        builder.Services.Configure<JsonOptions>(o =>
        {
            o.SerializerOptions.PropertyNamingPolicy = ApiJson.Options.PropertyNamingPolicy;
            o.SerializerOptions.PropertyNameCaseInsensitive = true;
            foreach (var c in ApiJson.Options.Converters) o.SerializerOptions.Converters.Add(c);
        });

        // Bad input (malformed JSON, wrong types) throws, so the error middleware below can return { "error": ... }.
        builder.Services.Configure<RouteHandlerOptions>(o => o.ThrowOnBadRequest = true);

        // SQLite today; switching to MySQL later = change this line + connection string only.
        builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite($"Data Source={DatabasePath}"));

        builder.Services.AddSingleton<TokenService>();
        builder.Services.AddScoped<AuthService>();
        builder.Services.AddScoped<NumberingService>();
        builder.Services.AddScoped<DocumentService>();      // M2
        builder.Services.AddScoped<BookingService>();
        builder.Services.AddScoped<PaymentService>();
        // TODO as members deliver: MessageService, CallService (M2), OfferService, ClientService,
        // DashboardService (M4).

        var app = builder.Build();

        // Business errors -> { "error": "..." } with the right status; unexpected errors -> 500.
        app.Use(async (ctx, next) =>
        {
            try { await next(); }
            catch (ServiceException ex)
            {
                ctx.Response.StatusCode = ex.StatusCode;
                await ctx.Response.WriteAsJsonAsync(new { error = ex.Message });
            }
            catch (BadHttpRequestException)
            {
                // Malformed JSON, missing body, wrong value type in the URL...
                ctx.Response.StatusCode = 400;
                await ctx.Response.WriteAsJsonAsync(new { error = "Invalid request data." });
            }
            catch (Exception)
            {
                ctx.Response.StatusCode = 500;
                await ctx.Response.WriteAsJsonAsync(new { error = "Unexpected server error." });
            }
        });

        // Every /api route needs a valid token, except login and register.
        app.Use(async (ctx, next) =>
        {
            var path = ctx.Request.Path.Value ?? "";
            var open = path.Equals("/api/auth/login", StringComparison.OrdinalIgnoreCase)
                    || path.Equals("/api/auth/register", StringComparison.OrdinalIgnoreCase)
                    || path.Equals("/api/ping", StringComparison.OrdinalIgnoreCase);
            if (open || !path.StartsWith("/api", StringComparison.OrdinalIgnoreCase)) { await next(); return; }

            var header = ctx.Request.Headers.Authorization.ToString();
            var token = header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? header[7..] : null;
            var info = app.Services.GetRequiredService<TokenService>().Validate(token);
            if (info == null)
            {
                ctx.Response.StatusCode = 401;
                await ctx.Response.WriteAsJsonAsync(new { error = "Please log in again." });
                return;
            }
            ctx.SetCaller(info);
            await next();
        });

        app.MapGet("/api/ping", () => Results.Ok(new { ok = true }));
        AuthEndpoints.Map(app);
        BookingEndpoints.Map(app);
        PaymentEndpoints.Map(app);
        // TODO: DocumentEndpoints, MessageEndpoints, CallEndpoints (M2);
        //       OfferEndpoints, ClientEndpoints, DashboardEndpoints (M4).

        // Create the database and the default admin on first start.
        using (var scope = app.Services.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
            await scope.ServiceProvider.GetRequiredService<AuthService>().EnsureDefaultAdminAsync();
            // TODO (M4): DbSeeder.SeedAsync(...) for demo offers and clients.
        }

        try
        {
            await app.StartAsync();
        }
        catch (Exception ex) when (ex is IOException or SocketException || ex.InnerException is SocketException)
        {
            await app.DisposeAsync();
            throw new InvalidOperationException(
                $"The server could not start on port {port}. Is another Agency instance already running?", ex);
        }
        _app = app;
    }

    public static async Task StopAsync()
    {
        if (_app == null) return;
        await _app.StopAsync();
        await _app.DisposeAsync();
        _app = null;
    }
}
