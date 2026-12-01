using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Notifications.Application.Commands.MarkAllRead;

/// <summary>Mark all unread notifications for a user as read. NTF-R07: invalidates Redis cache.</summary>
public sealed record MarkAllReadCommand(Guid UserId) : ICommand;
