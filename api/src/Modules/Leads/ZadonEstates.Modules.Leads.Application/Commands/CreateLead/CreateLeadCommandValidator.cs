using FluentValidation;

namespace ZadonEstates.Modules.Leads.Application.Commands.CreateLead;

/// <summary>Validates CreateLeadCommand. LDS-R03 (message max 500).</summary>
public sealed class CreateLeadCommandValidator : AbstractValidator<CreateLeadCommand>
{
    public CreateLeadCommandValidator()
    {
        RuleFor(x => x.ListingId)
            .NotEmpty().WithMessage("ListingId is required.");

        RuleFor(x => x.ActorId)
            .NotEmpty().WithMessage("ActorId is required.");

        // LDS-R08: message is optional but limited to 500 chars
        RuleFor(x => x.Message)
            .MaximumLength(500).WithMessage("Message must not exceed 500 characters.")
            .When(x => x.Message is not null);
    }
}
