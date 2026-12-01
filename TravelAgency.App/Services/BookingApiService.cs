using TravelAgency.Shared.Dtos;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.Services;

public class BookingApiService
{
    private readonly ApiClient _api = ApiClient.Instance;

    /// <summary>Agency: all bookings (optional status filter). Client: own bookings.</summary>
    public async Task<List<BookingDto>> GetBookingsAsync(BookingStatus? status = null)
        => await _api.GetAsync<List<BookingDto>>(status == null ? "/api/bookings" : $"/api/bookings?status={status}") ?? new();

    public Task<BookingDto?> GetBookingAsync(int id) => _api.GetAsync<BookingDto>($"/api/bookings/{id}");

    /// <summary>Client sends a booking request (Pending).</summary>
    public Task<BookingDto?> RequestBookingAsync(int offerId, int nbPeople)
        => _api.PostAsync<BookingDto>("/api/bookings", new CreateBookingRequest(offerId, nbPeople));

    /// <summary>Agency books for a client; starts Confirmed.</summary>
    public Task<BookingDto?> CreateForClientAsync(AgencyCreateBookingRequest request)
        => _api.PostAsync<BookingDto>("/api/bookings/for-client", request);

    public Task<BookingDto?> ConfirmAsync(int id) => _api.PostAsync<BookingDto>($"/api/bookings/{id}/confirm");

    public Task<BookingDto?> CancelAsync(int id) => _api.PostAsync<BookingDto>($"/api/bookings/{id}/cancel");
}
