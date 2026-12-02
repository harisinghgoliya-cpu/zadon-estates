using FluentValidation;

namespace ZadonEstates.Modules.Identity.Application.Commands.RefreshToken;

public sealed class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithErrorCode("COMMON_VALIDATION_FAILED");
        RuleFor(x => x.DeviceId)
            .NotEmpty().WithErrorCode("COMMON_VALIDATION_FAILED");
    }
}
