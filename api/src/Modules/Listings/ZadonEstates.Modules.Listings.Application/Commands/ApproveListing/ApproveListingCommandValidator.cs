using FluentValidation;

namespace ZadonEstates.Modules.Listings.Application.Commands.ApproveListing;

public sealed class ApproveListingCommandValidator : AbstractValidator<ApproveListingCommand>
{
    public ApproveListingCommandValidator()
    {
        RuleFor(x => x.ListingId).NotEmpty();
        RuleFor(x => x.AdminId).NotEmpty();
    }
}
