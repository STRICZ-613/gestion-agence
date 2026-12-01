using Microsoft.EntityFrameworkCore;
using TravelAgency.App.Server.Data;
using TravelAgency.Shared.Constants;
using TravelAgency.Shared.Dtos;
using TravelAgency.Shared.Enums;
using TravelAgency.Shared.Models;

namespace TravelAgency.App.Server.Auth;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokens;

    public AuthService(AppDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    public static string HashPassword(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    /// <summary>Returns null when credentials are wrong or the role does not match the chosen interface.</summary>
    public async Task<LoginResponse?> LoginAsync(LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == req.Username);
        if (user == null || user.Role != req.Role) return null;
        if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash)) return null;

        int? clientId = null;
        if (user.Role == UserRole.Client)
            clientId = await _db.Clients.Where(c => c.UserId == user.Id).Select(c => (int?)c.Id).FirstOrDefaultAsync();

        var token = _tokens.Create(new TokenInfo(user.Id, user.Username, user.Role, clientId));
        return new LoginResponse(token, user.Role, user.Username, clientId);
    }

    /// <summary>Self-registration: always creates a CLIENT account. Returns an error message or null on success.</summary>
    public async Task<string?> RegisterAsync(RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password) || string.IsNullOrWhiteSpace(req.Name))
            return "Username, password and name are required.";
        if (req.Password.Length < 4)
            return "Password must have at least 4 characters.";
        if (await _db.Users.AnyAsync(u => u.Username == req.Username))
            return "This username is already taken.";

        await CreateClientAccountAsync(req.Username, req.Password, req.Name, req.Phone, req.Email, req.PassportNo);
        return null;
    }

    /// <summary>
    /// Creates a User (role Client) + its Client profile. Also used by ClientService (M4)
    /// and BookingService (agency books for a new client). Caller must check the username is free.
    /// </summary>
    public async Task<Client> CreateClientAccountAsync(string username, string password, string name, string phone, string email, string passportNo)
    {
        var user = new User { Username = username, PasswordHash = HashPassword(password), Role = UserRole.Client };
        var client = new Client { User = user, Name = name, Phone = phone, Email = email, PassportNo = passportNo };
        _db.Clients.Add(client);
        await _db.SaveChangesAsync();
        return client;
    }

    /// <summary>Creates the default agency admin on first start.</summary>
    public async Task EnsureDefaultAdminAsync()
    {
        if (await _db.Users.AnyAsync(u => u.Role == UserRole.Agency)) return;
        _db.Users.Add(new User
        {
            Username = AppConstants.DefaultAdminUsername,
            PasswordHash = HashPassword(AppConstants.DefaultAdminPassword),
            Role = UserRole.Agency
        });
        await _db.SaveChangesAsync();
    }
}
