using FluentValidation;

namespace ZadonEstates.Modules.Verification.Application.Commands.SubmitKyc;

/// <summary>
/// VER-R02, VER-R03: validates KYC submission inputs before the handler runs.
/// </summary>
public sealed class SubmitKycCommandValidator : AbstractValidator<SubmitKycCommand>
{
    public SubmitKycCommandValidator()
    {
        RuleFor(x => x.ActorId)
            .NotEmpty();

        // VER-R02: DigiLocker reference must be present (non-empty)
        RuleFor(x => x.DigiLockerReference)
            .NotEmpty()
            .WithErrorCode("VER_DIGILOCKER_REF_REQUIRED")
            .WithMessage("DigiLocker reference is required.");

        // VER-R02: Aadhaar last-four must be exactly 4 digits
        RuleFor(x => x.AadhaarLastFour)
            .NotEmpty()
            .Matches(@"^\d{4}$")
            .WithErrorCode("VER_AADHAAR_LAST_FOUR_INVALID")
            .WithMessage("AadhaarLastFour must be exactly 4 digits.");

        // VER-R03: PAN must match standard Indian format AAAAA9999A
        RuleFor(x => x.Pan)
            .NotEmpty()
            .Matches(@"^[A-Z]{5}\d{4}[A-Z]$")
            .WithErrorCode("VER_PAN_FORMAT_INVALID")
            .WithMessage("PAN must be in the format AAAAA9999A (e.g. ABCDE1234F).");
    }
}
