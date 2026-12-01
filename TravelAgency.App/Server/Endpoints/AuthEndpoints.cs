using TravelAgency.App.Server.Auth;
using TravelAgency.Shared.Dtos;

namespace TravelAgency.App.Server.Endpoints;

public static class AuthEndpoints
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/auth");

        g.MapPost("/login", async (LoginRequest req, AuthService auth) =>
        {
            var result = await auth.LoginAsync(req);
            return result is null
                ? Results.Json(new { error = "Wrong username, password or interface." }, statusCode: 401)
                : Results.Ok(result);
        });

        g.MapPost("/register", async (RegisterRequest req, AuthService auth) =>
        {
            var error = await auth.RegisterAsync(req);
            return error is null ? Results.Ok(new { ok = true }) : Results.BadRequest(new { error });
        });
    }
}
