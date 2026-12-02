using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Notifications.Application.Abstractions;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Notifications.Application.Commands.RegisterDeviceToken;

/// <summary>
/// Upserts the caller's Expo push token.
/// NTF-R08: logs Platform only — never logs the token value (LOG-04).
/// </summary>
internal sealed partial class RegisterDeviceTokenCommandHandler(
    IDeviceTokenRepository repo,
    TimeProvider time,
    ILogger<RegisterDeviceTokenCommandHandler> logger)
    : ICommandHandler<RegisterDeviceTokenCommand>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "Device token registered. Module=Notifications UserId={UserId} Platform={Platform}")]
    private static partial void LogRegistered(ILogger logger, Guid userId, string platform);

    public async Task Handle(RegisterDeviceTokenCommand request, CancellationToken ct)
    {
        await repo.UpsertAsync(request.UserId, request.Token, request.Platform, time.GetUtcNow(), ct);
        LogRegistered(logger, request.UserId, request.Platform);
    }
}
