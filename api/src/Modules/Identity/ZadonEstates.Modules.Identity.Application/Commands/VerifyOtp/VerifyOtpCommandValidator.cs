using System.Text.RegularExpressions;
using FluentValidation;

namespace ZadonEstates.Modules.Identity.Application.Commands.VerifyOtp;

public sealed class VerifyOtpCommandValidator : AbstractValidator<VerifyOtpCommand>
{
    private static readonly Regex IndianMobileRegex =
        new(@"^\+91[6-9]\d{9}$", RegexOptions.Compiled);

    private static readonly Regex OtpRegex =
        new(@"^\d{6}$", RegexOptions.Compiled);

    public VerifyOtpCommandValidator()
    {
        // GEN-VAL-02: E.164 Indian mobile
        RuleFor(x => x.Phone)
            .NotEmpty().WithErrorCode("COMMON_VALIDATION_FAILED")
            .Matches(IndianMobileRegex)
                .WithErrorCode("COMMON_VALIDATION_FAILED")
                .WithMessage("Enter a valid Indian mobile number (+91 followed by 10 digits starting with 6–9)");

        // IDN-R02: OTP is exactly 6 digits
        RuleFor(x => x.Otp)
            .NotEmpty().WithErrorCode("COMMON_VALIDATION_FAILED")
            .Matches(OtpRegex)
                .WithErrorCode("COMMON_VALIDATION_FAILED")
                .WithMessage("OTP must be exactly 6 digits");

        RuleFor(x => x.DeviceId)
            .NotEmpty().WithErrorCode("COMMON_VALIDATION_FAILED")
            .WithMessage("DeviceId is required");

        // IDN-R11: consent version required at registration
        RuleFor(x => x.ConsentVersion)
            .NotEmpty().WithErrorCode("COMMON_VALIDATION_FAILED")
            .WithMessage("ConsentVersion is required");
    }
}
