namespace TravelAgency.Shared.Models;

public class Client
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }

    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string PassportNo { get; set; } = "";

    public List<Booking> Bookings { get; set; } = new();
    public List<Message> Messages { get; set; } = new();
    public List<CallLog> CallLogs { get; set; } = new();
}
