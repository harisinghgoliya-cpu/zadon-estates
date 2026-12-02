using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Modules.Identity.Domain.Entities;

namespace ZadonEstates.Modules.Identity.Infrastructure.Persistence.Repositories;

internal sealed class UserRepository(IdentityDbContext db) : IUserRepository
{
    public Task<User?> FindByPhoneHashAsync(string phoneHash, CancellationToken ct)
    {
        return db.Users.FirstOrDefaultAsync(u => u.PhoneHash == phoneHash, ct);
    }

    public Task<User?> FindByIdAsync(Guid id, CancellationToken ct)
    {
        return db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public async Task AddAsync(User user, CancellationToken ct)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
    }

    public Task<int> CountActiveRefreshTokensAsync(Guid userId, CancellationToken ct)
    {
        return db.RefreshTokens
            .CountAsync(rt => rt.UserId == userId && !rt.IsRevoked && rt.ExpiresAt > DateTimeOffset.UtcNow, ct);
    }

    public Task<RefreshToken?> FindRefreshTokenByHashAsync(string hash, CancellationToken ct)
    {
        return db.RefreshTokens.FirstOrDefaultAsync(rt => rt.TokenHash == hash, ct);
    }

    public async Task AddRefreshTokenAsync(RefreshToken token, CancellationToken ct)
    {
        db.RefreshTokens.Add(token);
        await db.SaveChangesAsync(ct);
    }

    public Task<RefreshToken?> GetOldestActiveRefreshTokenAsync(Guid userId, CancellationToken ct)
    {
        return db.RefreshTokens
            .Where(rt => rt.UserId == userId && !rt.IsRevoked && rt.ExpiresAt > DateTimeOffset.UtcNow)
            .OrderBy(rt => rt.CreatedAt)
            .FirstOrDefaultAsync(ct);
    }

    // IDN-T23: set the expected row version on the EF tracking entry for optimistic concurrency check
    public void SetRowVersion(User user, uint rowVersion)
    {
        db.Entry(user).Property(x => x.RowVersion).OriginalValue = rowVersion;
    }

    // GEN-SEC-03 / IDN-T08: revoke all tokens for a device when token reuse is detected
    public async Task RevokeAllTokensForDeviceAsync(Guid userId, string deviceId, CancellationToken ct)
    {
        var tokens = await db.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.DeviceId == deviceId && !rt.IsRevoked)
            .ToListAsync(ct);

        var now = DateTimeOffset.UtcNow;
        foreach (var token in tokens)
        {
            token.Revoke(now);
        }

        await db.SaveChangesAsync(ct);
    }
}
