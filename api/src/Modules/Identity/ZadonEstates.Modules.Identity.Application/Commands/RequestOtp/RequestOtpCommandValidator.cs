using System.Text.RegularExpressions;
using FluentValidation;

namespace ZadonEstates.Modules.Identity.Application.Commands.RequestOtp;

// GEN-VAL-02: E.164 Indian mobile: +91 followed by digit 6–9, then 9 more digits (10 total)
public sealed class RequestOtpCommandValidator : AbstractValidator<RequestOtpCommand>
{
    private static readonly Regex IndianMobileRegex =
        new(@"^\+91[6-9]\d{9}$", RegexOptions.Compiled);

    public RequestOtpCommandValidator()
    {
        RuleFor(x => x.Phone)
            .NotEmpty().WithErrorCode("COMMON_VALIDATION_FAILED")
            .Matches(IndianMobileRegex)
                .WithErrorCode("COMMON_VALIDATION_FAILED")
                .WithMessage("Enter a valid Indian mobile number (+91 followed by 10 digits starting with 6–9)");
    }
}
