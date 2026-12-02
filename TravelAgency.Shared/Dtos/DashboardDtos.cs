namespace TravelAgency.Shared.Dtos;

public class DashboardStatsDto
{
    public int TotalOffers { get; set; }
    public int ActiveOffers { get; set; }
    public int TotalClients { get; set; }
    public int PendingBookings { get; set; }
    public int ConfirmedBookings { get; set; }
    public int PaidBookings { get; set; }
    public int CancelledBookings { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalOutstanding { get; set; }
}