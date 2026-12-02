using TravelAgency.Shared.Enums;

namespace TravelAgency.Shared.Dtos;

public class OfferDto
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

public class OfferFilter
{
    public string? Search { get; set; }
    public OfferType? Type { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool? ActiveOnly { get; set; }
}