using ZadonEstates.Modules.Leads.Domain.Entities;

namespace ZadonEstates.Modules.Leads.Application.Abstractions;

public interface ILeadRepository
{
    Task<Lead?> FindByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Returns the active (non-expired, non-closed) lead for a given buyer + listing pair.
    /// Used for LDS-R03 duplicate prevention.
    /// </summary>
    Task<Lead?> FindActiveBuyerLeadAsync(Guid buyerId, Guid listingId, CancellationToken ct = default);

    Task AddAsync(Lead lead, CancellationToken ct = default);

    Task<(IReadOnlyList<Lead> Items, Guid? NextCursor)> GetByBuyerAsync(
        Guid buyerId, Guid? cursor, int pageSize, CancellationToken ct = default);

    Task<(IReadOnlyList<Lead> Items, Guid? NextCursor)> GetByListingAsync(
        Guid listingId, Guid? cursor, int pageSize, CancellationToken ct = default);
}
