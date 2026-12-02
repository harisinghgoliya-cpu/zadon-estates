using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Notifications.Application.Abstractions;

namespace ZadonEstates.Modules.Notifications.Infrastructure.Services;

/// <summary>
/// Development fallback: logs the push notification instead of sending it.
/// Registered when Notifications:PushProvider != "Expo".
/// LOG-04: logs title only — never logs the token or body content.
/// </summary>
internal sealed partial class ConsolePushSender(ILogger<ConsolePushSender> logger) : IPushSender
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "Push sent via Console. Provider=Console Title={Title}")]
    private static partial void LogPush(ILogger logger, string title);

    public Task SendAsync(string token, string title, string body, CancellationToken ct)
    {
        LogPush(logger, title);
        return Task.CompletedTask;
    }
}
