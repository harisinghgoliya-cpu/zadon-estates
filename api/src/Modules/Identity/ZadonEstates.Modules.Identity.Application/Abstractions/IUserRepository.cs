using ZadonEstates.Modules.Identity.Domain.Entities;

namespace ZadonEstates.Modules.Identity.Application.Abstractions;

public interface IUserRepository
{
    Task<User?> FindByPhoneHashAsync(string phoneHash, CancellationToken ct = default);
    Task<User?> FindByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);

    // IDN-T23: set expected row version for optimistic concurrency check
    void SetRowVersion(User user, uint rowVersion);

    // IDN-R10: device management
    Task<int> CountActiveRefreshTokensAsync(Guid userId, CancellationToken ct = default);
    Task<RefreshToken?> FindRefreshTokenByHashAsync(string hash, CancellationToken ct = default);
    Task AddRefreshTokenAsync(RefreshToken token, CancellationToken ct = default);
    Task<RefreshToken?> GetOldestActiveRefreshTokenAsync(Guid userId, CancellationToken ct = default);

    // GEN-SEC-03: token reuse detection — revoke all tokens for a device
    Task RevokeAllTokensForDeviceAsync(Guid userId, string deviceId, CancellationToken ct = default);
}
