using TravelAgency.Shared.Dtos;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.Services;

public class PaymentApiService
{
    private readonly ApiClient _api = ApiClient.Instance;

    public async Task<List<PaymentDto>> GetPaymentsAsync(int bookingId)
        => await _api.GetAsync<List<PaymentDto>>($"/api/bookings/{bookingId}/payments") ?? new();

    /// <summary>Agency only. The server creates the receipt.</summary>
    public Task<PaymentDto?> RecordPaymentAsync(int bookingId, decimal amount, PaymentMethod method)
        => _api.PostAsync<PaymentDto>("/api/payments", new CreatePaymentRequest(bookingId, amount, method));
}
