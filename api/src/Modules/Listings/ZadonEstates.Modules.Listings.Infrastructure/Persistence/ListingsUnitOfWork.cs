using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Shared.Application.Exceptions;
using ZadonEstates.Shared.Infrastructure.Audit;

namespace ZadonEstates.Modules.Listings.Infrastructure.Persistence;

/// <summary>
/// Coordinates a single Postgres transaction spanning ListingsDbContext and AuditDbContext.
/// AUD-06: listing data change and audit row are committed atomically.
/// </summary>
internal sealed class ListingsUnitOfWork(ListingsDbContext listingsDb, AuditDbContext auditDb)
    : IListingsUnitOfWork
{
    private IDbContextTransaction? _tx;

    public async Task BeginAsync(CancellationToken ct = default)
    {
        _tx = await listingsDb.Database.BeginTransactionAsync(ct);
        await auditDb.Database.UseTransactionAsync(_tx.GetDbTransaction(), ct);
    }

    /// <summary>
    /// Saves both contexts; translates DbUpdateConcurrencyException → ConflictException.
    /// </summary>
    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            await listingsDb.SaveChangesAsync(ct);
            await auditDb.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("COMMON_CONFLICT_VERSION",
                "Listing was updated by another request. Reload and retry.");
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
