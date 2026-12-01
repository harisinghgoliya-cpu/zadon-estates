using FluentValidation;

namespace ZadonEstates.Modules.Listings.Application.Commands.CreateListing;

/// <summary>Validates CreateListingCommand. LST-T02, LST-T03, LST-T04, LST-R08.</summary>
public sealed class CreateListingCommandValidator : AbstractValidator<CreateListingCommand>
{
    public CreateListingCommandValidator()
    {
        // LST-R08: title 10–100 chars
        RuleFor(x => x.Title)
            .NotEmpty()
            .MinimumLength(10).WithMessage("Title must be at least 10 characters. (LST-R08)")
            .MaximumLength(100).WithMessage("Title must not exceed 100 characters. (LST-R08)");

        // LST-R08: description 50–2000 chars
        RuleFor(x => x.Description)
            .NotEmpty()
            .MinimumLength(50).WithMessage("Description must be at least 50 characters. (LST-R08)")
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters. (LST-R08)");

        // LST-R02: price must be > 0
        RuleFor(x => x.PriceInPaise)
            .GreaterThan(0).WithMessage("Price must be greater than zero. (LST-R02)");

        // LST-R03: area must be > 0
        RuleFor(x => x.OriginalAreaValue)
            .GreaterThan(0).WithMessage("Area value must be greater than zero. (LST-R03)");

        RuleFor(x => x.AreaInSqMetres)
            .GreaterThan(0).WithMessage("Area in square metres must be greater than zero. (LST-R03)");

        RuleFor(x => x.OwnerId)
            .NotEmpty().WithMessage("OwnerId is required.");

        RuleFor(x => x.CityId)
            .NotEmpty().WithMessage("CityId is required.");

        RuleFor(x => x.LocalityId)
            .NotEmpty().WithMessage("LocalityId is required.");
    }
}
