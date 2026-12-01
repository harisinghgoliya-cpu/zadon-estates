using FluentValidation;

namespace ZadonEstates.Modules.Admin.Application.Commands.AdminRejectListing;

public sealed class AdminRejectListingCommandValidator : AbstractValidator<AdminRejectListingCommand>
{
    public AdminRejectListingCommandValidator()
    {
        RuleFor(x => x.ListingId).NotEmpty();
        RuleFor(x => x.AdminId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500); // ADM-R02: reason required
    }
}
