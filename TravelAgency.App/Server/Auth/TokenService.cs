using System.Collections.Concurrent;
using System.Security.Cryptography;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.Server.Auth;

/// <summary>Who is behind a token. ClientId is null for agency users.</summary>
public record TokenInfo(int UserId, string Username, UserRole Role, int? ClientId);

/// <summary>
/// Simple in-memory tokens: all tokens are lost when the agency app restarts
/// (users just log in again). Good enough for a local-network app.
/// </summary>
public class TokenService
{
    private readonly ConcurrentDictionary<string, TokenInfo> _tokens = new();

    public string Create(TokenInfo info)
    {
        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        _tokens[token] = info;
        return token;
    }

    public TokenInfo? Validate(string? token)
        => token != null && _tokens.TryGetValue(token, out var info) ? info : null;

    public void Revoke(string token) => _tokens.TryRemove(token, out _);
}
