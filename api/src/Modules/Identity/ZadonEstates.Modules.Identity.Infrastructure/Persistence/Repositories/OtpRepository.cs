using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Modules.Identity.Domain.Entities;

namespace ZadonEstates.Modules.Identity.Infrastructure.Persistence.Repositories;

internal sealed class OtpRepository(IdentityDbContext db) : IOtpRepository
{
    public Task<OtpRecord?> FindActiveByPhoneHashAsync(string phoneHash, CancellationToken ct)
    {
        return db.OtpRecords
            .Where(x => x.PhoneHash == phoneHash && !x.IsUsed)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(ct);
    }

    public async Task AddAsync(OtpRecord record, CancellationToken ct)
    {
        db.OtpRecords.Add(record);
        await db.SaveChangesAsync(ct);
    }

    public Task<int> CountSendsInWindowAsync(string phoneHash, DateTimeOffset since, CancellationToken ct)
    {
        return db.OtpSendLogs
            .CountAsync(x => x.PhoneHash == phoneHash && x.SentAt >= since, ct);
    }

    public async Task AddSendLogAsync(OtpSendLog log, CancellationToken ct)
    {
        db.OtpSendLogs.Add(log);
        await db.SaveChangesAsync(ct);
    }

    public Task<int> CountSendsTodayAsync(string phoneHash, DateTimeOffset dayStart, CancellationToken ct)
    {
        return db.OtpSendLogs
            .CountAsync(x => x.PhoneHash == phoneHash && x.SentAt >= dayStart, ct);
    }
}
