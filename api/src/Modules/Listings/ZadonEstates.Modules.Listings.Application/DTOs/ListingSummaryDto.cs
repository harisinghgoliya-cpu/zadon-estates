using ZadonEstates.Modules.Listings.Domain.Entities;

namespace ZadonEstates.Modules.Listings.Application.DTOs;

/// <summary>Lightweight summary for list views. LST-R02: price in paise.</summary>
public sealed record ListingSummaryDto(
    Guid Id,
    string Title,
    ListingType Type,
    ListingStatus Status,
    long PriceInPaise,
    decimal AreaInSqMetres,
    AreaUnit OriginalAreaUnit,
    decimal OriginalAreaValue,
    Guid CityId,
    Guid LocalityId,
    int PhotoCount,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
