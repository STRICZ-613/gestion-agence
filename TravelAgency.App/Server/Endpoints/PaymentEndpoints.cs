using TravelAgency.App.Server.Auth;
using TravelAgency.App.Server.Services;
using TravelAgency.Shared.Dtos;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.Server.Endpoints;

public static class PaymentEndpoints
{
    public static void Map(IEndpointRouteBuilder app)
    {
        // GET /api/bookings/{id}/payments lives in BookingEndpoints (same URL prefix).
        app.MapPost("/api/payments", async (HttpContext ctx, PaymentService s, CreatePaymentRequest req)
            => Results.Ok(await s.RecordAsync(ctx.GetCaller(), req))).RequireRole(UserRole.Agency);
    }
}
