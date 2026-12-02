namespace ZadonEstates.Modules.Identity.Application.Abstractions;

// GEN-SEC-03: JWT access tokens 15 min; refresh tokens 30 days, rotating, hashed, revocable
public interface IJwtTokenService
{
    // Returns signed JWT access token (15 min expiry — GEN-SEC-03)
    string GenerateAccessToken(Guid userId, IEnumerable<string> roles, Guid cityId);

    // Returns raw token (sent to client) + its SHA-256 hash (stored in DB)
    (string Token, string Hash) GenerateRefreshToken();

    bool TryParseAccessToken(string token, out Guid userId);
}
