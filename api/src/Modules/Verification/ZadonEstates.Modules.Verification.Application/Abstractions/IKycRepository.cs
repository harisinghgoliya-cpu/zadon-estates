using ZadonEstates.Modules.Verification.Domain.Entities;

namespace ZadonEstates.Modules.Verification.Application.Abstractions;

public interface IKycRepository
{
    Task<KycRecord?> FindByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<KycRecord?> FindByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(KycRecord record, CancellationToken ct = default);
}
