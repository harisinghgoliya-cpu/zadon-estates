using ZadonEstates.Modules.Search.Application.Queries.SearchListings;

namespace ZadonEstates.Modules.Search.Application.Abstractions;

public interface ISearchIndexService
{
    Task IndexListingAsync(ListingSearchDocument doc, CancellationToken ct = default);
    Task RemoveListingAsync(Guid listingId, CancellationToken ct = default);

    /// <summary>
    /// SRC-R01..R05: Search with filters, sort, and cursor pagination.
    /// Returns only Active listings (Meilisearch filter enforces Status = Active).
    /// </summary>
    Task<SearchResultsDto> SearchAsync(SearchListingsQuery query, CancellationToken ct = default);
}

/// <summary>
/// Denormalised search document indexed into Meilisearch.
/// SRC-R08: never contains phone, email, exact address, or KYC data.
/// </summary>
public sealed record ListingSearchDocument(
    string Id,              // listing ID as string (Meilisearch uses string primary keys)
    string Title,
    string Description,
    string Type,            // Plot/Flat/House/Land
    long PriceInPaise,
    decimal AreaInSqMetres,
    string OriginalAreaUnit,
    decimal OriginalAreaValue,
    string CityId,
    string LocalityId,
    string LocalityName,    // for full-text
    string Status,          // always "Active" when indexed
    DateTimeOffset ApprovedAt,
    double? Latitude = null,   // for map pins (GEN-VAL-04) — null if no pin dropped
    double? Longitude = null
);
