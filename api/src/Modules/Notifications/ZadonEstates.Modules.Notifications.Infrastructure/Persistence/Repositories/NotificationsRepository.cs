using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Notifications.Application.Abstractions;
using ZadonEstates.Modules.Notifications.Domain.Entities;

namespace ZadonEstates.Modules.Notifications.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of INotificationsRepository.
/// NTF-R05: queries exclude expired notifications.
/// NTF-R07: Redis cache invalidation is handled by NotificationsModule decorator (future Sprint).
///          This repository provides the DB-backed source of truth.
/// </summary>
internal sealed class NotificationsRepository(NotificationsDbContext db) : INotificationsRepository
{
    public async Task<IReadOnlyList<InAppNotification>> GetUnreadAsync(
        Guid userId, int limit, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        return await db.InAppNotifications
            .Where(n => n.UserId == userId && !n.IsRead && n.ExpiresAt > now)
            .OrderByDescending(n => n.CreatedAt)
            .Take(limit)
            .ToListAsync(ct);
    }

    public async Task<(IReadOnlyList<InAppNotification> Items, Guid? NextCursor)> GetAsync(
        Guid userId, Guid? cursor, int pageSize, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        IQueryable<InAppNotification> query = db.InAppNotifications
            .Where(n => n.UserId == userId && n.ExpiresAt > now)
            .OrderByDescending(n => n.CreatedAt);

        if (cursor.HasValue)
        {
            // Cursor is the Id of the last item seen; fetch items older than that item's CreatedAt.
            var cursorItem = await db.InAppNotifications
                .IgnoreQueryFilters() // ignore soft-delete — we just need the timestamp
                .Where(n => n.Id == cursor.Value)
                .Select(n => n.CreatedAt)
                .FirstOrDefaultAsync(ct);

            if (cursorItem != default)
            {
                query = query.Where(n => n.CreatedAt < cursorItem);
            }
        }

        // Fetch one extra to determine if there's a next page
        var items = await query.Take(pageSize + 1).ToListAsync(ct);
        Guid? nextCursor = null;
        if (items.Count > pageSize)
        {
            items = items.Take(pageSize).ToList();
            nextCursor = items[^1].Id;
        }

        return (items, nextCursor);
    }

    public async Task AddAsync(InAppNotification notification, CancellationToken ct)
    {
        await db.InAppNotifications.AddAsync(notification, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task<InAppNotification?> FindAsync(Guid id, CancellationToken ct)
    {
        return await db.InAppNotifications.FirstOrDefaultAsync(n => n.Id == id, ct);
    }

    public async Task<int> GetUnreadCountAsync(Guid userId, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        return await db.InAppNotifications
            .CountAsync(n => n.UserId == userId && !n.IsRead && n.ExpiresAt > now, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
    }

    public async Task<int> MarkAllReadAsync(Guid userId, DateTimeOffset now, CancellationToken ct)
    {
        // EF Core bulk update (ExecuteUpdateAsync) — avoids loading all entities into memory
        return await db.InAppNotifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s
                .SetProperty(n => n.IsRead, true)
                .SetProperty(n => n.ReadAt, now)
                .SetProperty(n => n.UpdatedAt, now), ct);
    }
}
