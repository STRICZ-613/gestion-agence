using TravelAgency.Shared.Enums;

namespace TravelAgency.Shared.Dtos;

public record PaymentDto(
    int Id,
    int BookingId,
    string BookingReference,
    decimal Amount,
    PaymentMethod Method,
    DateTime PaidAt);

public record CreatePaymentRequest(int BookingId, decimal Amount, PaymentMethod Method);
