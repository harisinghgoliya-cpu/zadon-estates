using FluentValidation;

namespace ZadonEstates.Modules.Admin.Application.Commands.AdminApproveListing;

public sealed class AdminApproveListingCommandValidator : AbstractValidator<AdminApproveListingCommand>
{
    public AdminApproveListingCommandValidator()
    {
        RuleFor(x => x.ListingId).NotEmpty();
        RuleFor(x => x.AdminId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500); // ADM-R02: reason required
    }
}
