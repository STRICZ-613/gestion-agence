namespace TravelAgency.App.Server.Services;

/// <summary>
/// ONE lock for every change that touches places, booking status, payments or document numbers.
/// BookingService and PaymentService take it; everything they call (NumberingService,
/// DocumentService.CreateInvoiceAsync / CreateReceiptAsync) runs while it is held.
///
/// Why: a number is computed from the highest existing one, so it is only safe if nobody else
/// can compute one before the row is saved. Same for places (no overbooking) and balances.
///
/// WARNING: the lock is not re-entrant. Code called from inside it (e.g. DocumentService)
/// must NOT call BookingService / PaymentService methods, or the app will freeze.
/// </summary>
internal static class BookingLock
{
    public static readonly SemaphoreSlim Gate = new(1, 1);
}
