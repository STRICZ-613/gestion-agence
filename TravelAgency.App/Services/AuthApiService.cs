using TravelAgency.App.Server;
using TravelAgency.Shared.Constants;
using TravelAgency.Shared.Dtos;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.Services;

/// <summary>
/// Login / register / logout. The login screen (Member 3) only needs:
///   await auth.LoginAsAgencyAsync(user, pass);                 // starts the server, then logs in
///   await auth.LoginAsClientAsync(user, pass, serverAddress);  // remembers the address
/// Every method throws ApiException with a message that can be shown as is.
/// </summary>
public class AuthApiService
{
    private readonly ApiClient _api = ApiClient.Instance;

    /// <summary>
    /// Agency sign-in: starts the embedded server, then checks the credentials through it.
    /// If the credentials are wrong, the server is stopped again.
    /// </summary>
    public async Task<LoginResponse> LoginAsAgencyAsync(string username, string password, int port = AppConstants.DefaultPort)
    {
        var startedHere = !ServerHost.IsRunning;
        try
        {
            await ServerHost.StartAsync(port);
        }
        catch (InvalidOperationException ex)
        {
            throw new ApiException(ex.Message, null, ex);   // e.g. port already used by another Agency instance
        }

        SessionManager.ServerAddress = $"localhost:{port}";
        try
        {
            return await LoginAsync(username, password, UserRole.Agency);
        }
        catch
        {
            if (startedHere) await ServerHost.StopAsync();
            throw;
        }
    }

    /// <summary>Client sign-in on the agency's server (address like "192.168.1.20:5000").</summary>
    public async Task<LoginResponse> LoginAsClientAsync(string username, string password, string serverAddress)
    {
        SessionManager.ServerAddress = NormalizeAddress(serverAddress);
        var res = await LoginAsync(username, password, UserRole.Client);
        SessionManager.SaveServerAddress(SessionManager.ServerAddress);
        return res;
    }

    /// <summary>Client self-registration on the agency's server. Does not log in.</summary>
    public async Task RegisterAsync(RegisterRequest request, string serverAddress)
    {
        SessionManager.ServerAddress = NormalizeAddress(serverAddress);
        await _api.PostAsync<object>("/api/auth/register", request);
        SessionManager.SaveServerAddress(SessionManager.ServerAddress);
    }

    /// <summary>Clears the session. For the agency it also stops the server (clients get disconnected).</summary>
    public async Task LogoutAsync()
    {
        var wasAgency = SessionManager.IsAgency;
        SessionManager.SignOut();
        if (wasAgency) await ServerHost.StopAsync();
    }

    private async Task<LoginResponse> LoginAsync(string username, string password, UserRole role)
    {
        var res = await _api.PostAsync<LoginResponse>("/api/auth/login", new LoginRequest(username, password, role))
                  ?? throw new ApiException("Empty answer from the server.");
        SessionManager.SignIn(res.Token, res.Role, res.Username, res.ClientId);
        return res;
    }

    /// <summary>Accepts "192.168.1.20", "192.168.1.20:5000" or "http://192.168.1.20:5000/".</summary>
    private static string NormalizeAddress(string address)
    {
        var a = (address ?? "").Trim();
        if (a.StartsWith("http://", StringComparison.OrdinalIgnoreCase)) a = a[7..];
        a = a.TrimEnd('/');
        if (a.Length == 0) return AppConstants.DefaultServerAddress;
        return a.Contains(':') ? a : $"{a}:{AppConstants.DefaultPort}";
    }
}
