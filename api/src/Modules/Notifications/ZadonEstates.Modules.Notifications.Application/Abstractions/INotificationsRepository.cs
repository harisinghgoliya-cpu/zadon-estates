using ZadonEstates.Modules.Notifications.Domain.Entities;

namespace ZadonEstates.Modules.Notifications.Application.Abstractions;

/// <summary>
/// Repository abstraction for in-app notifications.
/// NTF-R07: GetUnreadCountAsync is the source of truth; Redis cache layer wraps this.
/// </summary>
public interface INotificationsRepository
{
    Task<IReadOnlyList<InAppNotification>> GetUnreadAsync(Guid userId, int limit, CancellationToken ct);

    Task<(IReadOnlyList<InAppNotification> Items, Guid? NextCursor)> GetAsync(
        Guid userId, Guid? cursor, int pageSize, CancellationToken ct);

    Task AddAsync(InAppNotification notification, CancellationToken ct);

    Task<InAppNotification?> FindAsync(Guid id, CancellationToken ct);

    Task<int> GetUnreadCountAsync(Guid userId, CancellationToken ct);

    /// <summary>Mark all unread notifications for a user as read. Returns count updated.</summary>
    Task<int> MarkAllReadAsync(Guid userId, DateTimeOffset now, CancellationToken ct);

    /// <summary>Persist tracked changes (e.g. after MarkRead on a loaded entity).</summary>
    Task SaveChangesAsync(CancellationToken ct);
}
