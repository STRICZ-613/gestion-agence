using TravelAgency.Shared.Enums;

namespace TravelAgency.Shared.Models;

/// <summary>An invoice or a receipt (PDF stored on disk, path in PdfPath).</summary>
public class Document
{
    public int Id { get; set; }
    public string Number { get; set; } = "";      // FAC-2026-0001 / REC-2026-0001
    public DocumentType Type { get; set; }
    public int BookingId { get; set; }
    public Booking? Booking { get; set; }
    public int? PaymentId { get; set; }
    public Payment? Payment { get; set; }
    public DateTime IssuedAt { get; set; } = DateTime.Now;
    public decimal Amount { get; set; }
    public string PdfPath { get; set; } = "";
}
