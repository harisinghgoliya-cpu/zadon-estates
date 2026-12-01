using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Notifications.Application.Abstractions;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Notifications.Application.Commands.MarkAllRead;

internal sealed partial class MarkAllReadCommandHandler(
    INotificationsRepository repo,
    TimeProvider time,
    ILogger<MarkAllReadCommandHandler> logger)
    : ICommandHandler<MarkAllReadCommand>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "All notifications marked read. Module=Notifications UserId={UserId} Count={Count}")]
    private static partial void LogMarkedAll(ILogger logger, Guid userId, int count);

    public async Task Handle(MarkAllReadCommand request, CancellationToken ct)
    {
        var count = await repo.MarkAllReadAsync(request.UserId, time.GetUtcNow(), ct);
        LogMarkedAll(logger, request.UserId, count);
    }
}
