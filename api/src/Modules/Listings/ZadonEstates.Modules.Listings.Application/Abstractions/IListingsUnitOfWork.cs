namespace ZadonEstates.Modules.Listings.Application.Abstractions;

/// <summary>
/// Unit of work that commits both Listings and Audit writes in one DB transaction.
/// AUD-06: audit row and data change must share the same transaction.
/// </summary>
public interface IListingsUnitOfWork : IAsyncDisposable
{
    Task BeginAsync(CancellationToken ct = default);
    Task CommitAsync(CancellationToken ct = default);
    Task RollbackAsync(CancellationToken ct = default);

    /// <summary>
    /// Saves changes on listings and audit contexts.
    /// Implementations must translate DbUpdateConcurrencyException
    /// into ConflictException("COMMON_CONFLICT_VERSION", ...).
    /// </summary>
    Task SaveChangesAsync(CancellationToken ct = default);
}
