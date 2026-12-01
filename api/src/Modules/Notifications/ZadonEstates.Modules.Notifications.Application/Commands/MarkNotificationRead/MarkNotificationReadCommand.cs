using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Notifications.Application.Commands.MarkNotificationRead;

/// <summary>Mark a single notification as read. Handler returns 404 if not found or not owned by ActorId.</summary>
public sealed record MarkNotificationReadCommand(Guid NotificationId, Guid ActorId) : ICommand;
