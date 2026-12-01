using FluentValidation;

namespace ZadonEstates.Modules.Listings.Application.Commands.RejectListing;

public sealed class RejectListingCommandValidator : AbstractValidator<RejectListingCommand>
{
    public RejectListingCommandValidator()
    {
        RuleFor(x => x.ListingId).NotEmpty();
        RuleFor(x => x.AdminId).NotEmpty();
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Rejection reason is required for admin actions. (AUD-04)")
            .MinimumLength(10).WithMessage("Rejection reason must be at least 10 characters.")
            .MaximumLength(500).WithMessage("Rejection reason must not exceed 500 characters.");
    }
}
