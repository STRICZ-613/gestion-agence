using TravelAgency.Shared.Constants;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.Services;

/// <summary>Who is logged in on THIS instance, and which server it talks to.</summary>
public static class SessionManager
{
    /// <summary>host:port of the agency server. The Agency instance always uses localhost.</summary>
    public static string ServerAddress { get; set; } = AppConstants.DefaultServerAddress;

    public static string? Token { get; private set; }
    public static UserRole? Role { get; private set; }
    public static string? Username { get; private set; }
    /// <summary>Set for clients only.</summary>
    public static int? ClientId { get; private set; }

    public static bool IsLoggedIn => Token != null;
    public static bool IsAgency => Role == UserRole.Agency;
    public static bool IsClient => Role == UserRole.Client;

    public static void SignIn(string token, UserRole role, string username, int? clientId)
    {
        Token = token;
        Role = role;
        Username = username;
        ClientId = clientId;
    }

    public static void SignOut()
    {
        Token = null;
        Role = null;
        Username = null;
        ClientId = null;
    }
}
