using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Shared.Application.Exceptions;
using ZadonEstates.Shared.Infrastructure.Audit;

namespace ZadonEstates.Modules.Identity.Infrastructure.Persistence;

/// <summary>
/// Coordinates a single Postgres transaction spanning IdentityDbContext and AuditDbContext.
/// AUD-06: identity data change and audit row are committed atomically.
/// </summary>
internal sealed class IdentityUnitOfWork(IdentityDbContext identityDb, AuditDbContext auditDb)
    : IIdentityUnitOfWork
{
    private IDbContextTransaction? _tx;

    public async Task BeginAsync(CancellationToken ct = default)
    {
        _tx = await identityDb.Database.BeginTransactionAsync(ct);
        // Share the same transaction with AuditDbContext so both participate in same commit.
        await auditDb.Database.UseTransactionAsync(_tx.GetDbTransaction(), ct);
    }

    /// <summary>
    /// Saves both contexts; translates DbUpdateConcurrencyException → ConflictException (IDN-T23).
    /// </summary>
    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            await identityDb.SaveChangesAsync(ct);
            await auditDb.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("COMMON_CONFLICT_VERSION",
                "Profile was updated by another request. Reload and retry.");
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
