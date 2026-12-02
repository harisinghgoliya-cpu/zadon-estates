using FluentValidation;

namespace ZadonEstates.Modules.Verification.Application.Commands.RejectKyc;

public sealed class RejectKycCommandValidator : AbstractValidator<RejectKycCommand>
{
    public RejectKycCommandValidator()
    {
        RuleFor(x => x.AdminId).NotEmpty();
        RuleFor(x => x.RecordId).NotEmpty();

        // AUD-05: admin action must carry a reason
        RuleFor(x => x.Reason)
            .NotEmpty()
            .WithErrorCode("VER_ADMIN_REASON_REQUIRED")
            .WithMessage("A reason is required when rejecting KYC.");
    }
}
