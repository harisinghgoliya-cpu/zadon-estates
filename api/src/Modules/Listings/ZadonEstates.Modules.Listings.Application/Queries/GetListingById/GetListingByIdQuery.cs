using ZadonEstates.Modules.Listings.Application.DTOs;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Application.Queries.GetListingById;

/// <summary>
/// Dedicated query for GET /api/v1/listings/{id}.
/// ActorId is nullable — public can view Active listings without auth (GEN-API-09).
/// </summary>
public sealed record GetListingByIdQuery(Guid ListingId, Guid? ActorId) : IQuery<ListingDetailDto>;
