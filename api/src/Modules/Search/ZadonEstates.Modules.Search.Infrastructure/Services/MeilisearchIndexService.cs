using System.Globalization;
using System.Text;
using Meilisearch;
using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Search.Application.Abstractions;
using ZadonEstates.Modules.Search.Application.Queries.SearchListings;

namespace ZadonEstates.Modules.Search.Infrastructure.Services;

/// <summary>
/// SRC-R01..R05: Meilisearch-backed implementation of ISearchIndexService.
/// LOG-07: logs provider, operation, outcome — no payload (no PII).
/// SRC-R08: search results never contain phone, email, exact address, KYC.
/// </summary>
internal sealed partial class MeilisearchIndexService(
    MeilisearchClient client,
    ILogger<MeilisearchIndexService> logger) : ISearchIndexService
{
    private const string IndexName = "listings";

    [LoggerMessage(Level = LogLevel.Information,
        Message = "Search index updated. Provider=Meilisearch Operation=IndexListing Outcome=Queued Id={Id}")]
    private static partial void LogIndexed(ILogger logger, string id);

    [LoggerMessage(Level = LogLevel.Information,
        Message = "Search index removal queued. Provider=Meilisearch Operation=RemoveListing Id={Id}")]
    private static partial void LogRemoved(ILogger logger, string id);

    public async Task IndexListingAsync(ListingSearchDocument doc, CancellationToken ct)
    {
        var index = client.Index(IndexName);
        await index.AddDocumentsAsync([doc], cancellationToken: ct);
        LogIndexed(logger, doc.Id);
    }

    public async Task RemoveListingAsync(Guid listingId, CancellationToken ct)
    {
        var index = client.Index(IndexName);
        await index.DeleteOneDocumentAsync(listingId.ToString(), ct);
        LogRemoved(logger, listingId.ToString());
    }

    /// <summary>
    /// SRC-R01: filters Status = "Active" always.
    /// SRC-R02: applies type, price, area, city, locality filters.
    /// SRC-R03: full-text on title, description, localityName.
    /// SRC-R04: sort by relevance / price_asc / price_desc / newest.
    /// SRC-R05: cursor pagination, default 20, max 50.
    /// </summary>
    public async Task<SearchResultsDto> SearchAsync(SearchListingsQuery query, CancellationToken ct)
    {
        var index = client.Index(IndexName);

        var filterParts = new List<string> { "status = \"Active\"" };

        if (query.Types is { Length: > 0 })
        {
            var typeFilter = string.Join(" OR ", query.Types.Select(t => $"type = \"{t}\""));
            filterParts.Add($"({typeFilter})");
        }

        if (query.CityId is not null)
        {
            filterParts.Add($"cityId = \"{query.CityId}\"");
        }

        if (query.LocalityId is not null)
        {
            filterParts.Add($"localityId = \"{query.LocalityId}\"");
        }

        if (query.PriceMinPaise.HasValue)
        {
            filterParts.Add($"priceInPaise >= {query.PriceMinPaise.Value}");
        }

        if (query.PriceMaxPaise.HasValue)
        {
            filterParts.Add($"priceInPaise <= {query.PriceMaxPaise.Value}");
        }

        if (query.AreaMinSqM.HasValue)
        {
            filterParts.Add($"areaInSqMetres >= {query.AreaMinSqM.Value}");
        }

        if (query.AreaMaxSqM.HasValue)
        {
            filterParts.Add($"areaInSqMetres <= {query.AreaMaxSqM.Value}");
        }

        var filterExpression = string.Join(" AND ", filterParts);

        // SRC-R04: sort options
        string[] sort = query.SortBy switch
        {
            "price_asc" => ["priceInPaise:asc"],
            "price_desc" => ["priceInPaise:desc"],
            "newest" => ["approvedAt:desc"],
            _ => [], // "relevance" = default Meilisearch ranking
        };

        // SRC-R05: cursor pagination via Meilisearch offset/limit
        // Cursor encodes the offset as a base64-encoded integer string.
        var offset = DecodeCursor(query.Cursor);
        var limit = query.PageSize;

        var searchQuery = new SearchQuery
        {
            Filter = filterExpression,
            Sort = sort.Length > 0 ? sort : null,
            Offset = offset,
            Limit = limit + 1, // fetch one extra to determine if there's a next page
        };

        var result = await index.SearchAsync<ListingSearchDocument>(
            query.SearchText ?? string.Empty, searchQuery, ct);

        var hits = result.Hits.ToList();
        string? nextCursor = null;

        if (hits.Count > limit)
        {
            hits = hits.Take(limit).ToList();
            nextCursor = EncodeCursor(offset + limit);
        }

        // ISearchable<T> does not expose EstimatedTotalHits; use hits count as best effort.
        // Cast to SearchResult<T> if available for exact estimated count.
        var estimatedTotal = result is SearchResult<ListingSearchDocument> sr
            ? sr.EstimatedTotalHits
            : hits.Count;

        return new SearchResultsDto(
            Items: hits,
            NextCursor: nextCursor,
            EstimatedTotal: estimatedTotal);
    }

    private static int DecodeCursor(string? cursor)
    {
        if (cursor is null)
        {
            return 0;
        }

        try
        {
            var bytes = Convert.FromBase64String(cursor);
            return int.Parse(Encoding.UTF8.GetString(bytes), CultureInfo.InvariantCulture);
        }
        catch
        {
            return 0;
        }
    }

    private static string EncodeCursor(int offset)
    {
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(offset.ToString(CultureInfo.InvariantCulture)));
    }
}
