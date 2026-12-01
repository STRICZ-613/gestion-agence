using System.IO;
using System.Text.Json;
using TravelAgency.Shared.Constants;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.Services;

/// <summary>Who is logged in on THIS instance, and which server it talks to.</summary>
public static class SessionManager
{
    // Per-user file (not in the app folder, not in Git): %AppData%\TravelAgency\user-settings.json
    private static readonly string UserSettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TravelAgency", "user-settings.json");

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

    /// <summary>The server address the client used last time (to pre-fill the login screen).</summary>
    public static string LoadSavedServerAddress()
    {
        try
        {
            if (File.Exists(UserSettingsPath))
            {
                var saved = JsonSerializer.Deserialize<UserSettings>(File.ReadAllText(UserSettingsPath));
                if (!string.IsNullOrWhiteSpace(saved?.ServerAddress)) return saved.ServerAddress;
            }
        }
        catch (Exception) { /* unreadable file: fall back to the default */ }
        return AppConstants.DefaultServerAddress;
    }

    public static void SaveServerAddress(string address)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(UserSettingsPath)!);
            File.WriteAllText(UserSettingsPath, JsonSerializer.Serialize(new UserSettings(address)));
        }
        catch (Exception) { /* not critical: the user just types the address again next time */ }
    }

    private record UserSettings(string ServerAddress);
}
