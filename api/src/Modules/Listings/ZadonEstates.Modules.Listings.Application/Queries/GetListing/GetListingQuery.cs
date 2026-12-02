using ZadonEstates.Modules.Listings.Application.DTOs;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Application.Queries.GetListing;

/// <summary>
/// Get listing detail with signed photo URLs.
/// For non-owners: only Active listings are visible.
/// For deleted: only admins can see (enforced in handler via RequestingUserRole).
/// </summary>
public sealed record GetListingQuery(
    Guid ListingId,
    Guid? RequestingUserId,
    bool IsAdmin = false
) : IQuery<ListingDetailDto>;
