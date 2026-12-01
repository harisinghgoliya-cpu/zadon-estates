using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ZadonEstates.Modules.Verification.Application.Abstractions;
using ZadonEstates.Shared.Application.Exceptions;
using ZadonEstates.Shared.Infrastructure.Audit;
using ZadonEstates.Shared.Infrastructure.Outbox;

namespace ZadonEstates.Modules.Verification.Infrastructure.Persistence;

/// <summary>
/// Coordinates a single Postgres transaction spanning VerificationDbContext, AuditDbContext, and OutboxDbContext.
/// AUD-06: data change and audit row are committed atomically.
/// GEN-ARC-07: outbox message committed in same transaction as domain change.
/// </summary>
internal sealed class VerificationUnitOfWork(
    VerificationDbContext verificationDb,
    AuditDbContext auditDb,
    OutboxDbContext outboxDb)
    : IVerificationUnitOfWork
{
    private IDbContextTransaction? _tx;

    public async Task BeginAsync(CancellationToken ct = default)
    {
        _tx = await verificationDb.Database.BeginTransactionAsync(ct);
        await auditDb.Database.UseTransactionAsync(_tx.GetDbTransaction(), ct);
        await outboxDb.Database.UseTransactionAsync(_tx.GetDbTransaction(), ct);
    }

    /// <summary>
    /// Saves all three contexts; translates DbUpdateConcurrencyException → ConflictException.
    /// </summary>
    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            await verificationDb.SaveChangesAsync(ct);
            await auditDb.SaveChangesAsync(ct);
            await outboxDb.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("COMMON_CONFLICT_VERSION",
                "KYC record was updated by another request. Reload and retry.");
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
