using FluentValidation;

namespace ZadonEstates.Modules.Verification.Application.Commands.ApproveKyc;

public sealed class ApproveKycCommandValidator : AbstractValidator<ApproveKycCommand>
{
    public ApproveKycCommandValidator()
    {
        RuleFor(x => x.AdminId).NotEmpty();
        RuleFor(x => x.RecordId).NotEmpty();

        // AUD-05: admin action must carry a reason
        RuleFor(x => x.Note)
            .NotEmpty()
            .WithErrorCode("VER_ADMIN_NOTE_REQUIRED")
            .WithMessage("A note is required when approving KYC.");
    }
}
