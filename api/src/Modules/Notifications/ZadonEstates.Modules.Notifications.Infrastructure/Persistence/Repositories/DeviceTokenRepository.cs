using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Notifications.Application.Abstractions;
using ZadonEstates.Modules.Notifications.Domain.Entities;

namespace ZadonEstates.Modules.Notifications.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of IDeviceTokenRepository.
/// Upserts device tokens by (UserId, Token) — avoids duplicate rows for the same physical device.
/// NTF-R08: token is an opaque device identifier — no PII.
/// </summary>
internal sealed class DeviceTokenRepository(NotificationsDbContext db) : IDeviceTokenRepository
{
    public async Task UpsertAsync(
        Guid userId, string token, string platform, DateTimeOffset now, CancellationToken ct)
    {
        var existing = await db.DeviceTokens
            .IgnoreQueryFilters() // include soft-deleted rows so we can revive them
            .FirstOrDefaultAsync(t => t.UserId == userId && t.Token == token, ct);

        if (existing is not null)
        {
            existing.Refresh(now);
        }
        else
        {
            var entity = DeviceToken.Create(userId, token, platform, now);
            await db.DeviceTokens.AddAsync(entity, ct);
        }

        await db.SaveChangesAsync(ct);
    }
}
