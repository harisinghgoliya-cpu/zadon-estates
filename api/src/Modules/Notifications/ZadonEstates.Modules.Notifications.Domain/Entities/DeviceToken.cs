using ZadonEstates.Shared.Domain.Entities;

namespace ZadonEstates.Modules.Notifications.Domain.Entities;

/// <summary>
/// Stores an Expo push token for a user's device.
/// NTF-R08: token is a device identifier — no PII stored here.
/// One user can have multiple tokens (multiple devices).
/// </summary>
public sealed class DeviceToken : BaseEntity
{
    public Guid UserId { get; private set; }

    /// <summary>Expo push token, e.g. "ExponentPushToken[xxxx]".</summary>
    public string Token { get; private set; } = default!;

    /// <summary>"ios" or "android".</summary>
    public string Platform { get; private set; } = default!;

    public DateTimeOffset LastSeenAt { get; private set; }

    private DeviceToken() { }

    public static DeviceToken Create(Guid userId, string token, string platform, DateTimeOffset now)
    {
        return new DeviceToken
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            Token = token,
            Platform = platform,
            LastSeenAt = now,
            CreatedAt = now,
            UpdatedAt = now,
        };
    }

    /// <summary>Update LastSeenAt when the same token re-registers.</summary>
    public void Refresh(DateTimeOffset now)
    {
        LastSeenAt = now;
        UpdatedAt = now;
    }
}
