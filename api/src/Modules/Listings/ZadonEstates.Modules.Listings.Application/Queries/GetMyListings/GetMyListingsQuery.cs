using ZadonEstates.Modules.Listings.Application.DTOs;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Application.Queries.GetMyListings;

/// <summary>Paginated list of listings owned by the calling user. GEN-API-05: default 20, max 50.</summary>
public sealed record GetMyListingsQuery(
    Guid OwnerId,
    Guid? Cursor = null,
    int PageSize = 20
) : IQuery<CursorPage<ListingSummaryDto>>;
