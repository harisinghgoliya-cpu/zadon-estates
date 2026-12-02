using FluentValidation;

namespace ZadonEstates.Modules.Leads.Application.Commands.UpdateLeadStatus;

public sealed class UpdateLeadStatusCommandValidator : AbstractValidator<UpdateLeadStatusCommand>
{
    public UpdateLeadStatusCommandValidator()
    {
        RuleFor(x => x.LeadId)
            .NotEmpty().WithMessage("LeadId is required.");

        RuleFor(x => x.ActorId)
            .NotEmpty().WithMessage("ActorId is required.");

        RuleFor(x => x.Action)
            .IsInEnum().WithMessage("Action must be a valid LeadStatusAction.");
    }
}
