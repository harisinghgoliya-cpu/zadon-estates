using FluentValidation;

namespace ZadonEstates.Modules.Listings.Application.Commands.ReactivateListing;

public sealed class ReactivateListingCommandValidator : AbstractValidator<ReactivateListingCommand>
{
    public ReactivateListingCommandValidator()
    {
        RuleFor(x => x.ListingId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
    }
}
