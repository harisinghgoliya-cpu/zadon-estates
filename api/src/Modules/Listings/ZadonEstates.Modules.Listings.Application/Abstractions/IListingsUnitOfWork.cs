namespace ZadonEstates.Modules.Listings.Application.Abstractions;

/// <summary>
/// Unit of work that commits Listings, Audit, and Outbox writes in one DB transaction.
/// AUD-06: audit row and data change must share the same transaction.
/// GEN-ARC-07: outbox message committed in same transaction as domain change.
/// </summary>
public interface IListingsUnitOfWork : IAsyncDisposable
{
    Task BeginAsync(CancellationToken ct = default);
    Task CommitAsync(CancellationToken ct = default);
    Task RollbackAsync(CancellationToken ct = default);

    /// <summary>
    /// Saves changes on listings, audit and outbox contexts atomically.
    /// Implementations must translate DbUpdateConcurrencyException
    /// into ConflictException("COMMON_CONFLICT_VERSION", ...).
    /// </summary>
    Task SaveChangesAsync(CancellationToken ct = default);
}
