using TravelAgency.Shared.Enums;

namespace TravelAgency.Shared.Models;

public class Offer
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public OfferType Type { get; set; }
    public string Destination { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal PricePerPerson { get; set; }
    public int PlacesAvailable { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; } = true;
}
