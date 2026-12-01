using TravelAgency.App.Server.Auth;
using TravelAgency.App.Server.Services;
using TravelAgency.Shared.Dtos;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.Server.Endpoints;

public static class BookingEndpoints
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/bookings");

        // Agency: all (optional ?status=Pending). Client: own only (filtered in the service).
        g.MapGet("", async (HttpContext ctx, BookingService s, BookingStatus? status)
            => Results.Ok(await s.ListAsync(ctx.GetCaller(), status)));

        g.MapGet("/{id:int}", async (HttpContext ctx, BookingService s, int id)
            => Results.Ok(await s.GetAsync(ctx.GetCaller(), id)));

        g.MapPost("", async (HttpContext ctx, BookingService s, CreateBookingRequest req)
            => Results.Ok(await s.CreateByClientAsync(ctx.GetCaller(), req))).RequireRole(UserRole.Client);

        g.MapPost("/for-client", async (BookingService s, AgencyCreateBookingRequest req)
            => Results.Ok(await s.CreateForClientAsync(req))).RequireRole(UserRole.Agency);

        g.MapPost("/{id:int}/confirm", async (BookingService s, int id)
            => Results.Ok(await s.ConfirmAsync(id))).RequireRole(UserRole.Agency);

        g.MapPost("/{id:int}/cancel", async (BookingService s, int id)
            => Results.Ok(await s.CancelAsync(id))).RequireRole(UserRole.Agency);

        g.MapGet("/{id:int}/payments", async (HttpContext ctx, PaymentService s, int id)
            => Results.Ok(await s.ListForBookingAsync(ctx.GetCaller(), id)));
    }
}
