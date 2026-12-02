using ZadonEstates.Modules.Search.Application.Abstractions;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Search.Application.Queries.SearchListings;

/// <summary>
/// SRC-R01..R05: delegates all search, filter, sort and pagination to ISearchIndexService.
/// The handler is intentionally thin — business rules live in the domain/validator,
/// and Meilisearch query construction lives in the infrastructure implementation.
/// </summary>
internal sealed class SearchListingsQueryHandler(ISearchIndexService searchService)
    : IQueryHandler<SearchListingsQuery, SearchResultsDto>
{
    public Task<SearchResultsDto> Handle(SearchListingsQuery request, CancellationToken cancellationToken)
    {
        return searchService.SearchAsync(request, cancellationToken);
    }
}
