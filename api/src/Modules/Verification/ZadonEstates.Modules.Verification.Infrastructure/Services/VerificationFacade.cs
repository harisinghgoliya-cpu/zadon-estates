using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Verification.Application.Abstractions;
using ZadonEstates.Modules.Verification.Domain.Entities;
using ZadonEstates.Modules.Verification.Infrastructure.Persistence;

namespace ZadonEstates.Modules.Verification.Infrastructure.Services;

/// <summary>
/// VER-R04, VER-R05: facade used by Listings/Leads modules to check KYC and RERA status
/// without crossing into Verification module internals (GEN-ARC-03).
/// </summary>
internal sealed class VerificationFacade(VerificationDbContext db) : IVerificationFacade
{
    public async Task<bool> IsKycVerifiedAsync(Guid userId, CancellationToken ct = default)
    {
        return await db.KycRecords
            .AnyAsync(r => r.UserId == userId && r.Status == KycStatus.KycVerified, ct);
    }

    public async Task<bool> HasValidReraAsync(Guid userId, CancellationToken ct = default)
    {
        return await db.KycRecords
            .AnyAsync(r => r.UserId == userId
                        && r.Status == KycStatus.KycVerified
                        && r.ReraNumber != null, ct);
    }
}
