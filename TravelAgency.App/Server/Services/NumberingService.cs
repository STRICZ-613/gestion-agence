using Microsoft.EntityFrameworkCore;
using TravelAgency.App.Server.Data;
using TravelAgency.Shared.Constants;

namespace TravelAgency.App.Server.Services;

/// <summary>
/// Sequential numbers per year: RES-2026-0001, FAC-2026-0001, REC-2026-0001.
/// The next number = highest existing number of this year + 1, so numbers are never reused
/// and never edited. Only call it while BookingLock is held (BookingService / PaymentService
/// already do), otherwise two callers could get the same number. The unique indexes on
/// Booking.Reference and Document.Number are the last safety net.
/// </summary>
public class NumberingService
{
    private readonly AppDbContext _db;

    public NumberingService(AppDbContext db) => _db = db;

    public async Task<string> NextBookingReferenceAsync()
    {
        var prefix = YearPrefix(AppConstants.BookingPrefix);
        var existing = await _db.Bookings.Where(b => b.Reference.StartsWith(prefix)).Select(b => b.Reference).ToListAsync();
        return Next(prefix, existing);
    }

    public Task<string> NextInvoiceNumberAsync() => NextDocumentNumberAsync(AppConstants.InvoicePrefix);

    public Task<string> NextReceiptNumberAsync() => NextDocumentNumberAsync(AppConstants.ReceiptPrefix);

    private async Task<string> NextDocumentNumberAsync(string type)
    {
        var prefix = YearPrefix(type);
        var existing = await _db.Documents.Where(d => d.Number.StartsWith(prefix)).Select(d => d.Number).ToListAsync();
        return Next(prefix, existing);
    }

    private static string YearPrefix(string type) => $"{type}-{DateTime.Now.Year}-";

    private static string Next(string prefix, List<string> existing)
    {
        var max = existing
            .Select(n => int.TryParse(n[prefix.Length..], out var v) ? v : 0)
            .DefaultIfEmpty(0)
            .Max();
        return $"{prefix}{max + 1:D4}";
    }
}
