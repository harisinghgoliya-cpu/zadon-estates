using ZadonEstates.Modules.Search.Application.Abstractions;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Search.Application.Queries.SearchListings;

/// <summary>
/// SRC-R01: returns only Active listings.
/// SRC-R02: filters by type, price range, area range, cityId, localityId.
/// SRC-R03: full-text on title, description, locality name.
/// SRC-R04: sort by relevance, price_asc, price_desc, newest.
/// SRC-R05: cursor pagination, default 20, max 50.
/// </summary>
public sealed record SearchListingsQuery(
    string? SearchText,
    string? CityId,
    string? LocalityId,
    string[]? Types,            // Plot/Flat/House/Land (multi-select)
    long? PriceMinPaise,
    long? PriceMaxPaise,
    decimal? AreaMinSqM,
    decimal? AreaMaxSqM,
    string SortBy = "relevance",    // relevance | price_asc | price_desc | newest
    string? Cursor = null,
    int PageSize = 20
) : IQuery<SearchResultsDto>;

public sealed record SearchResultsDto(
    IReadOnlyList<ListingSearchDocument> Items,
    string? NextCursor,
    int EstimatedTotal
);
