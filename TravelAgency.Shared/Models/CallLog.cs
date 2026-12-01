using TravelAgency.Shared.Enums;

namespace TravelAgency.Shared.Models;

public class CallLog
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public Client? Client { get; set; }
    public bool InitiatedByAgency { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.Now;
    public DateTime? AnsweredAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public CallStatus Status { get; set; } = CallStatus.Ringing;
}
