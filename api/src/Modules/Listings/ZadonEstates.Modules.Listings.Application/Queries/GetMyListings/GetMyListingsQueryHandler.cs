using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Modules.Listings.Application.DTOs;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Application.Queries.GetMyListings;

internal sealed class GetMyListingsQueryHandler(IListingRepository listingRepo)
    : IQueryHandler<GetMyListingsQuery, CursorPage<ListingSummaryDto>>
{
    // GEN-API-05: max 50
    private const int MaxPageSize = 50;

    public async Task<CursorPage<ListingSummaryDto>> Handle(GetMyListingsQuery request, CancellationToken ct)
    {
        var pageSize = Math.Clamp(request.PageSize, 1, MaxPageSize);
        return await listingRepo.GetByOwnerAsync(request.OwnerId, request.Cursor, pageSize, ct);
    }
}
