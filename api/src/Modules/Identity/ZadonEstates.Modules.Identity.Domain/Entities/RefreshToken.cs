using ZadonEstates.Shared.Domain.Entities;

namespace ZadonEstates.Modules.Identity.Domain.Entities;

// GEN-SEC-03: Refresh tokens: 30 days, rotating, stored hashed, revocable
// IDN-R10: Max 5 active devices — oldest revoked when 6th signs in
public sealed class RefreshToken : BaseEntity
{
    public Guid UserId { get; private set; }

    // SHA-256 of the actual raw token (never store raw token)
    public string TokenHash { get; private set; } = default!;

    public string DeviceId { get; private set; } = default!;
    public string? DeviceName { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public bool IsRevoked { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }

    private RefreshToken() { }

    public static RefreshToken Create(
        Guid userId,
        string tokenHash,
        string deviceId,
        string? deviceName,
        DateTimeOffset now)
    {
        return new RefreshToken
        {
            UserId = userId,
            TokenHash = tokenHash,
            DeviceId = deviceId,
            DeviceName = deviceName,
            ExpiresAt = now.AddDays(30), // GEN-SEC-03
            IsRevoked = false,
            CreatedAt = now,
            UpdatedAt = now,
        };
    }

    public void Revoke(DateTimeOffset now)
    {
        IsRevoked = true;
        RevokedAt = now;
        UpdatedAt = now;
    }

    public bool IsValid(DateTimeOffset now)
    {
        return !IsRevoked && now < ExpiresAt;
    }
}
