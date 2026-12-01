using Microsoft.EntityFrameworkCore;
using TravelAgency.App.Server.Data;
using TravelAgency.Shared.Constants;

namespace TravelAgency.App.Server.Services;

/// <summary>
/// Sequential numbers per year: RES-2026-0001, FAC-2026-0001, REC-2026-0001.
/// Numbers are derived from the highest existing one (never reused, no edits).
/// Calls are serialized with a lock so two requests cannot get the same number.
/// </summary>
public class NumberingService
{
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private readonly AppDbContext _db;

    public NumberingService(AppDbContext db) => _db = db;

    public Task<string> NextBookingReferenceAsync()
        => NextAsync(AppConstants.BookingPrefix, async p => await _db.Bookings.Where(b => b.Reference.StartsWith(p)).Select(b => b.Reference).ToListAsync());

    public Task<string> NextInvoiceNumberAsync()
        => NextAsync(AppConstants.InvoicePrefix, async p => await _db.Documents.Where(d => d.Number.StartsWith(p)).Select(d => d.Number).ToListAsync());

    public Task<string> NextReceiptNumberAsync()
        => NextAsync(AppConstants.ReceiptPrefix, async p => await _db.Documents.Where(d => d.Number.StartsWith(p)).Select(d => d.Number).ToListAsync());

    private async Task<string> NextAsync(string prefix, Func<string, Task<List<string>>> load)
    {
        await Gate.WaitAsync();
        try
        {
            var full = $"{prefix}-{DateTime.Now.Year}-";
            var existing = await load(full);
            var max = existing
                .Select(n => int.TryParse(n[full.Length..], out var v) ? v : 0)
                .DefaultIfEmpty(0)
                .Max();
            return $"{full}{max + 1:D4}";
        }
        finally { Gate.Release(); }
    }
}
