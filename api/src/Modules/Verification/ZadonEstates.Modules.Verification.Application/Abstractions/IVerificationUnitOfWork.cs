namespace ZadonEstates.Modules.Verification.Application.Abstractions;

/// <summary>
/// Unit of work that commits Verification, Audit, and Outbox writes in one DB transaction.
/// AUD-06: data change and audit row are committed atomically.
/// GEN-ARC-07: outbox message committed in same transaction as domain change.
/// </summary>
public interface IVerificationUnitOfWork : IAsyncDisposable
{
    Task BeginAsync(CancellationToken ct = default);
    Task CommitAsync(CancellationToken ct = default);
    Task RollbackAsync(CancellationToken ct = default);

    /// <summary>
    /// Saves all contexts; translates DbUpdateConcurrencyException
    /// into ConflictException("COMMON_CONFLICT_VERSION", ...).
    /// </summary>
    Task SaveChangesAsync(CancellationToken ct = default);
}
