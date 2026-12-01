using ZadonEstates.Modules.Listings.Domain.Entities;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Application.Commands.CreateListing;

/// <summary>Create a listing in Draft state. LST-T01.</summary>
public sealed record CreateListingCommand(
    Guid OwnerId,
    Guid CityId,
    Guid LocalityId,
    Guid? LandmarkId,
    ListingType Type,
    string Title,
    string Description,
    long PriceInPaise,
    decimal OriginalAreaValue,
    AreaUnit OriginalAreaUnit,
    // AreaInSqMetres is derived server-side from OriginalAreaValue + OriginalAreaUnit
    // For fixed units (SqFt, Gaj, Acre, SqMetres) the factor is applied in the handler.
    // Bigha/Biswa factors come from district master data (GEN-ARC-08: no hard-coded factors here).
    decimal AreaInSqMetres,
    string? AddressLine,
    string? ReraNumber
) : ICommand<Guid>;
