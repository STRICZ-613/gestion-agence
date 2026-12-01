using TravelAgency.Shared.Enums;

namespace TravelAgency.Shared.Dtos;

public record LoginRequest(string Username, string Password, UserRole Role);

/// <summary>ClientId is null for agency users.</summary>
public record LoginResponse(string Token, UserRole Role, string Username, int? ClientId);

public record RegisterRequest(string Username, string Password, string Name, string Phone, string Email, string PassportNo);
