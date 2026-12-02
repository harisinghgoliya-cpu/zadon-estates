namespace ZadonEstates.Modules.Notifications.Application.Abstractions;

/// <summary>
/// Sends a push notification to a device via Expo (or console in dev).
/// NTF-R08: title/body from template only — no PII passed here.
/// LOG-04: implementations log outcome only, never token or message content.
/// </summary>
public interface IPushSender
{
    Task SendAsync(string expoPushToken, string title, string body, CancellationToken ct = default);
}
