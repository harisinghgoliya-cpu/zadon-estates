using ZadonEstates.Modules.Listings.Domain.Entities;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Application.Commands.UpdateListing;

/// <summary>
/// Update listing fields.
/// LST-R10: Draft/PendingReview → full update; Active → minor update (description + price only).
/// </summary>
public sealed record UpdateListingCommand(
    Guid ListingId,
    Guid UserId,        // For ownership check (GEN-API-07)
    string Title,
    string Description,
    long PriceInPaise,
    decimal OriginalAreaValue,
    AreaUnit OriginalAreaUnit,
    decimal AreaInSqMetres,
    string? AddressLine,
    uint RowVersion      // Optimistic concurrency
) : ICommand;
