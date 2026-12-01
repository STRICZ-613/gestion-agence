using TravelAgency.Shared.Enums;

namespace TravelAgency.Shared.Dtos;

public record BookingDto(
    int Id,
    string Reference,
    int ClientId,
    string ClientName,
    int OfferId,
    string OfferTitle,
    int NbPeople,
    decimal TotalAmount,
    decimal AmountPaid,
    decimal Balance,
    BookingStatus Status,
    BookingSource Source,
    DateTime CreatedAt);

/// <summary>Client sends a booking request (client identity comes from the token).</summary>
public record CreateBookingRequest(int OfferId, int NbPeople);

/// <summary>
/// Agency books for a client. Either ClientId (existing client) or NewClient (account created on the spot).
/// </summary>
public record AgencyCreateBookingRequest(
    int? ClientId,
    NewClientInfo? NewClient,
    int OfferId,
    int NbPeople);

public record NewClientInfo(
    string Name,
    string Phone,
    string Email,
    string PassportNo,
    string TempUsername,
    string TempPassword);
