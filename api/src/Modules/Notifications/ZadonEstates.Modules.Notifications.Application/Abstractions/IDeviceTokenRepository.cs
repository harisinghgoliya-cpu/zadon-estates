namespace ZadonEstates.Modules.Notifications.Application.Abstractions;

/// <summary>
/// Repository abstraction for device push tokens.
/// NTF-R08: token stored as opaque device identifier — no PII.
/// </summary>
public interface IDeviceTokenRepository
{
    /// <summary>
    /// Upsert a device token: if (userId, token) exists refresh LastSeenAt,
    /// otherwise create a new DeviceToken.
    /// </summary>
    Task UpsertAsync(Guid userId, string token, string platform, DateTimeOffset now, CancellationToken ct);
}
