namespace TravelAgency.Shared.Models;

/// <summary>Chat message or inbox delivery (when DocumentId is set).</summary>
public class Message
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public Client? Client { get; set; }
    public bool FromAgency { get; set; }
    public string Content { get; set; } = "";
    public DateTime SentAt { get; set; } = DateTime.Now;
    public bool IsRead { get; set; }
    public int? DocumentId { get; set; }
    public Document? Document { get; set; }
}
