using Microsoft.EntityFrameworkCore;
using TravelAgency.App.Server.Auth;
using TravelAgency.App.Server.Data;
using TravelAgency.Shared.Dtos;
using TravelAgency.Shared.Enums;
using TravelAgency.Shared.Models;

namespace TravelAgency.App.Server.Services;

public class PaymentService
{
    private readonly AppDbContext _db;
    private readonly BookingService _bookings;
    private readonly DocumentService _documents;

    public PaymentService(AppDbContext db, BookingService bookings, DocumentService documents)
    {
        _db = db;
        _bookings = bookings;
        _documents = documents;
    }

    public async Task<List<PaymentDto>> ListForBookingAsync(TokenInfo caller, int bookingId)
    {
        await _bookings.EnsureCanSeeAsync(caller, bookingId);
        var list = await _db.Payments.Include(p => p.Booking).Where(p => p.BookingId == bookingId).ToListAsync();
        return list.OrderBy(p => p.PaidAt).Select(ToDto).ToList();
    }

    /// <summary>
    /// Records a full or partial payment on a Confirmed booking and creates its receipt.
    /// The amount can never exceed the remaining balance; when the balance reaches 0 the booking becomes Paid.
    /// </summary>
    public async Task<PaymentDto> RecordAsync(TokenInfo caller, CreatePaymentRequest req)
    {
        if (req.Amount <= 0) throw new ServiceException("The amount must be greater than zero.");

        // Same lock as BookingService: a payment and a cancel on the same booking cannot overlap.
        await BookingLock.Gate.WaitAsync();
        try
        {
            await using var tx = await _db.Database.BeginTransactionAsync();
            var booking = await _db.Bookings.Include(b => b.Payments).FirstOrDefaultAsync(b => b.Id == req.BookingId)
                          ?? throw ServiceException.NotFound("Booking");

            if (booking.Status != BookingStatus.Confirmed)
                throw new ServiceException(booking.Status == BookingStatus.Pending
                    ? "Confirm the booking before recording a payment."
                    : $"A {booking.Status} booking cannot receive payments.", 409);

            var balance = booking.TotalAmount - booking.Payments.Sum(p => p.Amount);
            if (req.Amount > balance)
                throw new ServiceException($"The amount exceeds the remaining balance ({balance}).");

            var payment = new Payment { BookingId = booking.Id, Amount = req.Amount, Method = req.Method, PaidAt = DateTime.Now };
            _db.Payments.Add(payment);

            if (req.Amount == balance) booking.Status = BookingStatus.Paid;
            await _db.SaveChangesAsync();

            await _documents.CreateReceiptAsync(payment.Id, caller.Username);
            await tx.CommitAsync();

            payment.Booking = booking;
            return ToDto(payment);
        }
        finally { BookingLock.Gate.Release(); }
    }

    private static PaymentDto ToDto(Payment p)
        => new(p.Id, p.BookingId, p.Booking?.Reference ?? "", p.Amount, p.Method, p.PaidAt);
}
