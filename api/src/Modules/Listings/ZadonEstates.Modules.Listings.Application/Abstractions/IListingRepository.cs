using ZadonEstates.Modules.Listings.Application.DTOs;
using ZadonEstates.Modules.Listings.Domain.Entities;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Application.Abstractions;

public interface IListingRepository
{
    Task<Listing?> FindByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Listing listing, CancellationToken ct = default);
    Task<int> CountActiveByOwnerAsync(Guid ownerId, CancellationToken ct = default);
    Task<CursorPage<ListingSummaryDto>> GetByOwnerAsync(Guid ownerId, Guid? cursor, int pageSize, CancellationToken ct = default);
    Task<CursorPage<ListingSummaryDto>> GetPendingReviewAsync(Guid? cursor, int pageSize, CancellationToken ct = default);
}
