using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ZadonEstates.Modules.Leads.Application.Abstractions;
using ZadonEstates.Shared.Application.Exceptions;
using ZadonEstates.Shared.Infrastructure.Audit;
using ZadonEstates.Shared.Infrastructure.Outbox;

namespace ZadonEstates.Modules.Leads.Infrastructure.Persistence;

/// <summary>
/// Coordinates a single Postgres transaction spanning LeadsDbContext, AuditDbContext, and OutboxDbContext.
/// AUD-06: lead data change and audit row are committed atomically.
/// GEN-ARC-07: outbox message committed in same transaction as domain change.
/// </summary>
internal sealed class LeadsUnitOfWork(
    LeadsDbContext leadsDb,
    AuditDbContext auditDb,
    OutboxDbContext outboxDb)
    : ILeadsUnitOfWork
{
    private IDbContextTransaction? _tx;

    public async Task BeginAsync(CancellationToken ct = default)
    {
        _tx = await leadsDb.Database.BeginTransactionAsync(ct);
        await auditDb.Database.UseTransactionAsync(_tx.GetDbTransaction(), ct);
        await outboxDb.Database.UseTransactionAsync(_tx.GetDbTransaction(), ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            await leadsDb.SaveChangesAsync(ct);
            await auditDb.SaveChangesAsync(ct);
            await outboxDb.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("COMMON_CONFLICT_VERSION",
                "Lead was updated by another request. Reload and retry.");
        }
    }

    public async Task CommitAsync(CancellationToken ct = default)
    {
        if (_tx is not null)
        {
            await _tx.CommitAsync(ct);
        }
    }

    public async Task RollbackAsync(CancellationToken ct = default)
    {
        if (_tx is not null)
        {
            await _tx.RollbackAsync(ct);
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_tx is not null)
        {
            await _tx.DisposeAsync();
        }
    }
}
