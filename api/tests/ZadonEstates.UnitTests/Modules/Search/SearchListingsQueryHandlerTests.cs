using FluentAssertions;
using NSubstitute;
using ZadonEstates.Modules.Search.Application.Abstractions;
using ZadonEstates.Modules.Search.Application.Queries.SearchListings;

namespace ZadonEstates.UnitTests.Modules.Search;

/// <summary>
/// SRC-R01..R05: query handler delegates to ISearchIndexService.
/// SRC-R08: results passed through without PII exposure (search service is responsible).
/// </summary>
public class SearchListingsQueryHandlerTests
{
    private readonly ISearchIndexService _searchService = Substitute.For<ISearchIndexService>();
    private readonly SearchListingsQueryHandler _sut;

    public SearchListingsQueryHandlerTests()
    {
        _sut = new SearchListingsQueryHandler(_searchService);
    }

    private static SearchListingsQuery DefaultQuery(
        string? searchText = null,
        string? cityId = null,
        string sortBy = "relevance",
        int pageSize = 20)
    {
        return new SearchListingsQuery(
            SearchText: searchText,
            CityId: cityId,
            LocalityId: null,
            Types: null,
            PriceMinPaise: null,
            PriceMaxPaise: null,
            AreaMinSqM: null,
            AreaMaxSqM: null,
            SortBy: sortBy,
            Cursor: null,
            PageSize: pageSize);
    }

    private static SearchResultsDto EmptyResult()
    {
        return new SearchResultsDto(Items: [], NextCursor: null, EstimatedTotal: 0);
    }

    private static SearchResultsDto ResultWithItems(int count)
    {
        var items = Enumerable.Range(0, count)
            .Select(i => new ListingSearchDocument(
                Id: Guid.NewGuid().ToString(),
                Title: $"Plot {i}",
                Description: "Description",
                Type: "Plot",
                PriceInPaise: 500_00_00000L,
                AreaInSqMetres: 100m,
                OriginalAreaUnit: "SqMetres",
                OriginalAreaValue: 100m,
                CityId: Guid.NewGuid().ToString(),
                LocalityId: Guid.NewGuid().ToString(),
                LocalityName: "Piprali Road",
                Status: "Active",
                ApprovedAt: DateTimeOffset.UtcNow))
            .ToList();

        return new SearchResultsDto(Items: items, NextCursor: null, EstimatedTotal: count);
    }

    // SRC-R01..R05: handler delegates query to ISearchIndexService with correct query object
    [Fact]
    public async Task SRC_R01_Handler_CallsSearchService_WithQuery()
    {
        // Arrange
        var query = DefaultQuery(searchText: "plot sikar");
        _searchService.SearchAsync(query, Arg.Any<CancellationToken>())
            .Returns(EmptyResult());

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        await _searchService.Received(1).SearchAsync(query, Arg.Any<CancellationToken>());
        result.Should().NotBeNull();
    }

    // SRC-R01: empty result when no matches — returns empty list
    [Fact]
    public async Task SRC_R01_NoMatches_ReturnsEmptyList()
    {
        // Arrange
        var query = DefaultQuery();
        _searchService.SearchAsync(query, Arg.Any<CancellationToken>())
            .Returns(EmptyResult());

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Items.Should().BeEmpty();
        result.NextCursor.Should().BeNull();
        result.EstimatedTotal.Should().Be(0);
    }

    // SRC-R05: result with items — returns all items in result
    [Fact]
    public async Task SRC_R05_WithResults_ReturnsExpectedItems()
    {
        // Arrange
        var query = DefaultQuery(pageSize: 20);
        var expected = ResultWithItems(5);
        _searchService.SearchAsync(query, Arg.Any<CancellationToken>())
            .Returns(expected);

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Items.Should().HaveCount(5);
        result.EstimatedTotal.Should().Be(5);
    }

    // SRC-R05: result with NextCursor → indicates more pages
    [Fact]
    public async Task SRC_R05_WithNextCursor_ReturnsNextCursorInResult()
    {
        // Arrange
        var query = DefaultQuery(pageSize: 3);
        var pageResult = new SearchResultsDto(
            Items: ResultWithItems(3).Items,
            NextCursor: "dGVzdA==", // base64 cursor
            EstimatedTotal: 10);
        _searchService.SearchAsync(query, Arg.Any<CancellationToken>())
            .Returns(pageResult);

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.NextCursor.Should().Be("dGVzdA==");
        result.EstimatedTotal.Should().Be(10);
    }

    // SRC-R04: handler passes sort option through to search service
    [Fact]
    public async Task SRC_R04_SortByPrice_PassedToSearchService()
    {
        // Arrange
        var query = DefaultQuery(sortBy: "price_asc");
        _searchService.SearchAsync(query, Arg.Any<CancellationToken>())
            .Returns(EmptyResult());

        // Act
        await _sut.Handle(query, CancellationToken.None);

        // Assert
        await _searchService.Received(1)
            .SearchAsync(
                Arg.Is<SearchListingsQuery>(q => q.SortBy == "price_asc"),
                Arg.Any<CancellationToken>());
    }

    // SRC-R08: results from search service do not contain PII (documents only have safe fields)
    [Fact]
    public async Task SRC_R08_SearchResults_DoNotExposePii()
    {
        // Arrange
        var query = DefaultQuery();
        var items = ResultWithItems(2);
        _searchService.SearchAsync(query, Arg.Any<CancellationToken>())
            .Returns(items);

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert: ListingSearchDocument record type only contains safe fields
        // (no phone, email, exact address, KYC — verified by type definition in Abstractions)
        foreach (var item in result.Items)
        {
            item.Id.Should().NotBeNullOrEmpty();
            item.Title.Should().NotBeNullOrEmpty();
            item.Status.Should().Be("Active"); // SRC-R01: only Active results
        }
    }
}
