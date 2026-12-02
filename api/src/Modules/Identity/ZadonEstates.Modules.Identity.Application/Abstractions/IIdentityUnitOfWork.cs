namespace ZadonEstates.Modules.Identity.Application.Abstractions;

/// <summary>
/// Unit of work that commits both Identity and Audit writes in one DB transaction.
/// AUD-06: audit row and data change must share the same transaction.
/// </summary>
public interface IIdentityUnitOfWork : IAsyncDisposable
{
    Task BeginAsync(CancellationToken ct = default);
    Task CommitAsync(CancellationToken ct = default);
    Task RollbackAsync(CancellationToken ct = default);

    /// <summary>
    /// Saves changes on identity and audit contexts.
    /// Implementations must translate DbUpdateConcurrencyException
    /// into ConflictException("COMMON_CONFLICT_VERSION", ...) — IDN-T23.
    /// </summary>
    Task SaveChangesAsync(CancellationToken ct = default);
}
