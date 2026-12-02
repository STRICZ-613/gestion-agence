namespace TravelAgency.Shared.Dtos;

public class ClientDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string PassportNo { get; set; } = "";
    public string Username { get; set; } = "";
}

public class CreateClientRequest
{
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string PassportNo { get; set; } = "";
    public string Username { get; set; } = "";
    public string TemporaryPassword { get; set; } = "";
}