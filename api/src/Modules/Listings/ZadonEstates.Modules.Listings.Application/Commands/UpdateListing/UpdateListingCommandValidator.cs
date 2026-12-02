using FluentValidation;

namespace ZadonEstates.Modules.Listings.Application.Commands.UpdateListing;

public sealed class UpdateListingCommandValidator : AbstractValidator<UpdateListingCommand>
{
    public UpdateListingCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MinimumLength(10).WithMessage("Title must be at least 10 characters. (LST-R08)")
            .MaximumLength(100).WithMessage("Title must not exceed 100 characters. (LST-R08)");

        RuleFor(x => x.Description)
            .NotEmpty()
            .MinimumLength(50).WithMessage("Description must be at least 50 characters. (LST-R08)")
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters. (LST-R08)");

        RuleFor(x => x.PriceInPaise)
            .GreaterThan(0).WithMessage("Price must be greater than zero. (LST-R02)");

        RuleFor(x => x.OriginalAreaValue)
            .GreaterThan(0).WithMessage("Area value must be greater than zero. (LST-R03)");

        RuleFor(x => x.AreaInSqMetres)
            .GreaterThan(0).WithMessage("Area in square metres must be greater than zero. (LST-R03)");

        RuleFor(x => x.ListingId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
