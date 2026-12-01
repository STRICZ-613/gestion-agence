using TravelAgency.Shared.Enums;

namespace TravelAgency.Shared.Models;

public class Booking
{
    public int Id { get; set; }
    public string Reference { get; set; } = "";   // RES-2026-0001
    public int ClientId { get; set; }
    public Client? Client { get; set; }
    public int OfferId { get; set; }
    public Offer? Offer { get; set; }
    public int NbPeople { get; set; }
    public decimal TotalAmount { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public BookingSource Source { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<Payment> Payments { get; set; } = new();
    public List<Document> Documents { get; set; } = new();
}
