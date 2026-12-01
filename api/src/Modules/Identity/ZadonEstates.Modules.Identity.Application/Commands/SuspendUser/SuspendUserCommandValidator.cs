using FluentValidation;

namespace ZadonEstates.Modules.Identity.Application.Commands.SuspendUser;

// IDN-R13: reason required for admin suspend (AUD-05)
public sealed class SuspendUserCommandValidator : AbstractValidator<SuspendUserCommand>
{
    public SuspendUserCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Reason)
            .NotEmpty()
            .WithErrorCode("COMMON_VALIDATION_FAILED")
            .WithMessage("Reason is required for admin suspend action.")
            .MaximumLength(500)
            .WithErrorCode("COMMON_VALIDATION_FAILED")
            .WithMessage("Reason must not exceed 500 characters.");
    }
}
