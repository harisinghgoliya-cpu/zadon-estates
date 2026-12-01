using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Notifications.Application.Abstractions;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Modules.Notifications.Application.Commands.MarkNotificationRead;

/// <summary>NTF-R07: invalidate Redis unread count cache on mark-read.</summary>
internal sealed partial class MarkNotificationReadCommandHandler(
    INotificationsRepository repo,
    TimeProvider time,
    ILogger<MarkNotificationReadCommandHandler> logger)
    : ICommandHandler<MarkNotificationReadCommand>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "Notification marked read. Module=Notifications NotificationId={NotificationId} UserId={UserId}")]
    private static partial void LogMarkedRead(ILogger logger, Guid notificationId, Guid userId);

    public async Task Handle(MarkNotificationReadCommand request, CancellationToken ct)
    {
        var notification = await repo.FindAsync(request.NotificationId, ct)
            ?? throw new NotFoundException($"Notification {request.NotificationId} not found.");

        // GEN-API-07: return 404 when user asks for someone else's private resource
        if (notification.UserId != request.ActorId)
        {
            throw new NotFoundException($"Notification {request.NotificationId} not found.");
        }

        notification.MarkRead(time.GetUtcNow());
        await repo.SaveChangesAsync(ct);
        // NTF-R07: Redis cache invalidation happens in the infrastructure layer.

        LogMarkedRead(logger, request.NotificationId, request.ActorId);
    }
}
