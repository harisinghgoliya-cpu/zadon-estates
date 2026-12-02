using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Verification.Application.Abstractions;
using ZadonEstates.Modules.Verification.Domain.Entities;

namespace ZadonEstates.Modules.Verification.Infrastructure.Persistence.Repositories;

internal sealed class KycRepository(VerificationDbContext db) : IKycRepository
{
    public async Task<KycRecord?> FindByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await db.KycRecords.FirstOrDefaultAsync(r => r.UserId == userId, ct);
    }

    public async Task<KycRecord?> FindByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await db.KycRecords.FirstOrDefaultAsync(r => r.Id == id, ct);
    }

    public async Task AddAsync(KycRecord record, CancellationToken ct = default)
    {
        await db.KycRecords.AddAsync(record, ct);
    }
}
