using FluentValidation;

namespace ZadonEstates.Modules.Listings.Application.Commands.DeactivateListing;

public sealed class DeactivateListingCommandValidator : AbstractValidator<DeactivateListingCommand>
{
    public DeactivateListingCommandValidator()
    {
        RuleFor(x => x.ListingId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
    }
}
