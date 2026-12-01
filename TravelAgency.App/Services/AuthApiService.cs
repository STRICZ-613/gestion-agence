using TravelAgency.Shared.Dtos;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.Services;

public class AuthApiService
{
    private readonly ApiClient _api = ApiClient.Instance;

    /// <summary>Logs in and stores the session. Throws ApiException with a friendly message on failure.</summary>
    public async Task<LoginResponse> LoginAsync(string username, string password, UserRole role)
    {
        var res = await _api.PostAsync<LoginResponse>("/api/auth/login", new LoginRequest(username, password, role))
                  ?? throw new ApiException("Empty answer from the server.");
        SessionManager.SignIn(res.Token, res.Role, res.Username, res.ClientId);
        return res;
    }

    public Task RegisterAsync(RegisterRequest request)
        => _api.PostAsync<object>("/api/auth/register", request);

    public void Logout() => SessionManager.SignOut();
}
