using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Notifications.Application.Abstractions;

namespace ZadonEstates.Modules.Notifications.Infrastructure.Services;

/// <summary>
/// Sends push notifications via Expo's push API.
/// Expo handles iOS APNs and Android FCM routing transparently.
/// NTF-R08: title/body from templates only — no PII in payload.
/// LOG-04: logs outcome only — never logs the token or message content.
/// </summary>
internal sealed partial class ExpoPushSender(
    HttpClient httpClient,
    ILogger<ExpoPushSender> logger) : IPushSender
{
    private const string ExpoApiUrl = "https://exp.host/--/api/v2/push/send";

    [LoggerMessage(Level = LogLevel.Information,
        Message = "Push sent. Provider=Expo Outcome={Outcome}")]
    private static partial void LogOutcome(ILogger logger, string outcome);

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "Push send failed. Provider=Expo Outcome=Error")]
    private static partial void LogError(ILogger logger, Exception ex);

    public async Task SendAsync(string token, string title, string body, CancellationToken ct)
    {
        // Safety guard: only send to Expo push tokens
        if (!token.StartsWith("ExponentPushToken[", StringComparison.Ordinal))
        {
            return;
        }

        var payload = new
        {
            to = token,
            title,
            body,
            sound = "default",
        };

        try
        {
            var response = await httpClient.PostAsJsonAsync(ExpoApiUrl, payload, ct);
            // LOG-04: log outcome only, never token or message content
            LogOutcome(logger, response.IsSuccessStatusCode ? "Success" : "Failed");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogError(logger, ex);
        }
    }
}
