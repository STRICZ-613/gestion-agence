using TravelAgency.Shared.Enums;

namespace TravelAgency.App.Server.Auth;

/// <summary>
/// Helpers every endpoint file uses:
///   var caller = ctx.GetCaller();                       // who is calling (TokenInfo)
///   group.MapPost(...).RequireRole(UserRole.Agency);    // agency only
/// Authentication itself (valid token) is enforced for ALL /api routes in ServerHost,
/// except login / register.
/// </summary>
public static class AuthExtensions
{
    private const string Key = "caller";

    public static void SetCaller(this HttpContext ctx, TokenInfo info) => ctx.Items[Key] = info;

    /// <summary>The authenticated caller. Only valid on routes behind the auth middleware.</summary>
    public static TokenInfo GetCaller(this HttpContext ctx)
        => ctx.Items[Key] as TokenInfo ?? throw new InvalidOperationException("No authenticated caller.");

    public static RouteHandlerBuilder RequireRole(this RouteHandlerBuilder builder, UserRole role)
        => builder.AddEndpointFilter(async (ctx, next) =>
        {
            if (ctx.HttpContext.GetCaller().Role != role)
                return Results.Json(new { error = "You are not allowed to do this." }, statusCode: 403);
            return await next(ctx);
        });
}
