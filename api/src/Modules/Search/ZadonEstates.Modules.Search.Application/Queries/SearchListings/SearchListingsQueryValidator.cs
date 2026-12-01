using FluentValidation;

namespace ZadonEstates.Modules.Search.Application.Queries.SearchListings;

/// <summary>
/// SRC-R05: PageSize 1–50 (GEN-API-05).
/// SRC-R04: SortBy must be one of relevance/price_asc/price_desc/newest.
/// SRC-R02: price ranges must be non-negative if provided.
/// </summary>
public sealed class SearchListingsQueryValidator : AbstractValidator<SearchListingsQuery>
{
    private static readonly string[] ValidSortOptions = ["relevance", "price_asc", "price_desc", "newest"];

    public SearchListingsQueryValidator()
    {
        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 50)
            .WithMessage("PageSize must be between 1 and 50 (GEN-API-05, SRC-R05).");

        RuleFor(x => x.SortBy)
            .Must(s => ValidSortOptions.Contains(s))
            .WithMessage("SortBy must be one of: relevance, price_asc, price_desc, newest (SRC-R04).");

        When(x => x.PriceMinPaise.HasValue, () =>
            RuleFor(x => x.PriceMinPaise!.Value)
                .GreaterThanOrEqualTo(0)
                .WithMessage("PriceMinPaise must be >= 0 (SRC-R02)."));

        When(x => x.PriceMaxPaise.HasValue, () =>
            RuleFor(x => x.PriceMaxPaise!.Value)
                .GreaterThanOrEqualTo(0)
                .WithMessage("PriceMaxPaise must be >= 0 (SRC-R02)."));

        When(x => x.AreaMinSqM.HasValue, () =>
            RuleFor(x => x.AreaMinSqM!.Value)
                .GreaterThanOrEqualTo(0)
                .WithMessage("AreaMinSqM must be >= 0 (SRC-R02)."));

        When(x => x.AreaMaxSqM.HasValue, () =>
            RuleFor(x => x.AreaMaxSqM!.Value)
                .GreaterThanOrEqualTo(0)
                .WithMessage("AreaMaxSqM must be >= 0 (SRC-R02)."));
    }
}
