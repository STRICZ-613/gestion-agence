namespace TravelAgency.App.Server.Services;

/// <summary>
/// *** PLACEHOLDER created by Member 1 so the solution builds. ***
/// Member 2 owns this file: replace the bodies with the real PDF generation
/// (QuestPDF), saving the Document row and delivering it to the client's inbox.
/// Keep these two method signatures, BookingService / PaymentService call them.
/// </summary>
public class DocumentService
{
    /// <summary>Called by BookingService when a booking becomes Confirmed.</summary>
    public Task CreateInvoiceAsync(int bookingId) => Task.CompletedTask;

    /// <summary>Called by PaymentService after a payment is recorded. staffName = agency user who received it.</summary>
    public Task CreateReceiptAsync(int paymentId, string staffName) => Task.CompletedTask;
}
