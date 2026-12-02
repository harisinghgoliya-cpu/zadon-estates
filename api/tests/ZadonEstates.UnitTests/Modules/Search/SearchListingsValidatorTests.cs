using FluentAssertions;
using ZadonEstates.Modules.Search.Application.Queries.SearchListings;

namespace ZadonEstates.UnitTests.Modules.Search;

/// <summary>
/// SRC-R05: PageSize 1-50 (GEN-API-05).
/// SRC-R04: SortBy must be one of relevance/price_asc/price_desc/newest.
/// SRC-R02: price ranges must be non-negative if provided.
/// </summary>
public class SearchListingsValidatorTests
{
    private readonly SearchListingsQueryValidator _sut = new();

    private static SearchListingsQuery ValidQuery()
    {
        return new SearchListingsQuery(
            SearchText: null,
            CityId: null,
            LocalityId: null,
            Types: null,
            PriceMinPaise: null,
            PriceMaxPaise: null,
            AreaMinSqM: null,
            AreaMaxSqM: null,
            SortBy: "relevance",
            Cursor: null,
            PageSize: 20);
    }

    // SRC-R05: PageSize 0 → validation failure
    [Fact]
    public void SRC_R05_PageSizeZero_ShouldFail()
    {
        var query = ValidQuery() with { PageSize = 0 };
        var result = _sut.Validate(query);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(SearchListingsQuery.PageSize));
    }

    // SRC-R05: PageSize 51 → validation failure
    [Fact]
    public void SRC_R05_PageSize51_ShouldFail()
    {
        var query = ValidQuery() with { PageSize = 51 };
        var result = _sut.Validate(query);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(SearchListingsQuery.PageSize));
    }

    // SRC-R05: PageSize 1 → valid
    [Fact]
    public void SRC_R05_PageSizeOne_ShouldPass()
    {
        var query = ValidQuery() with { PageSize = 1 };
        var result = _sut.Validate(query);
        result.Errors.Should().NotContain(e => e.PropertyName == nameof(SearchListingsQuery.PageSize));
    }

    // SRC-R05: PageSize 50 → valid (max)
    [Fact]
    public void SRC_R05_PageSize50_ShouldPass()
    {
        var query = ValidQuery() with { PageSize = 50 };
        var result = _sut.Validate(query);
        result.Errors.Should().NotContain(e => e.PropertyName == nameof(SearchListingsQuery.PageSize));
    }

    // SRC-R04: SortBy "invalid" → validation failure
    [Fact]
    public void SRC_R04_SortByInvalid_ShouldFail()
    {
        var query = ValidQuery() with { SortBy = "invalid_sort" };
        var result = _sut.Validate(query);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(SearchListingsQuery.SortBy));
    }

    // SRC-R04: SortBy "relevance" → valid
    [Fact]
    public void SRC_R04_SortByRelevance_ShouldPass()
    {
        var result = _sut.Validate(ValidQuery());
        result.Errors.Should().NotContain(e => e.PropertyName == nameof(SearchListingsQuery.SortBy));
    }

    // SRC-R04: all valid sort options pass
    [Theory]
    [InlineData("relevance")]
    [InlineData("price_asc")]
    [InlineData("price_desc")]
    [InlineData("newest")]
    public void SRC_R04_ValidSortOptions_ShouldPass(string sortBy)
    {
        var query = ValidQuery() with { SortBy = sortBy };
        var result = _sut.Validate(query);
        result.Errors.Should().NotContain(e => e.PropertyName == nameof(SearchListingsQuery.SortBy));
    }

    // SRC-R02: PriceMinPaise -1 → validation failure
    [Fact]
    public void SRC_R02_PriceMinNegative_ShouldFail()
    {
        var query = ValidQuery() with { PriceMinPaise = -1 };
        var result = _sut.Validate(query);
        result.IsValid.Should().BeFalse();
    }

    // SRC-R02: PriceMinPaise 0 → valid
    [Fact]
    public void SRC_R02_PriceMinZero_ShouldPass()
    {
        var query = ValidQuery() with { PriceMinPaise = 0 };
        var result = _sut.Validate(query);
        result.Errors.Should().NotContain(e => e.PropertyName.Contains("PriceMin"));
    }

    // SRC-R02: PriceMaxPaise -1 → validation failure
    [Fact]
    public void SRC_R02_PriceMaxNegative_ShouldFail()
    {
        var query = ValidQuery() with { PriceMaxPaise = -1 };
        var result = _sut.Validate(query);
        result.IsValid.Should().BeFalse();
    }

    // All valid: no errors
    [Fact]
    public void SRC_AllValid_ShouldPass()
    {
        var query = ValidQuery() with
        {
            SearchText = "plot in sikar",
            PageSize = 20,
            SortBy = "newest",
            PriceMinPaise = 100_00000L,
            PriceMaxPaise = 500_00_00000L,
            AreaMinSqM = 50m,
            AreaMaxSqM = 500m,
        };

        var result = _sut.Validate(query);
        result.IsValid.Should().BeTrue();
    }
}
