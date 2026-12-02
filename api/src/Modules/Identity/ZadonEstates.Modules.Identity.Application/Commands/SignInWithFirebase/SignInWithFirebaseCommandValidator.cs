using FluentValidation;

namespace ZadonEstates.Modules.Identity.Application.Commands.SignInWithFirebase;

public sealed class SignInWithFirebaseCommandValidator : AbstractValidator<SignInWithFirebaseCommand>
{
    public SignInWithFirebaseCommandValidator()
    {
        // IDN-R14: a Firebase ID token is required for the backend to verify
        RuleFor(x => x.FirebaseIdToken)
            .NotEmpty().WithErrorCode("COMMON_VALIDATION_FAILED")
            .WithMessage("FirebaseIdToken is required");

        // IDN-R05: preferred language, when supplied, must be "hi" or "en"
        When(x => x.PreferredLanguage is not null, () =>
        {
            RuleFor(x => x.PreferredLanguage)
                .Must(lang => lang is "hi" or "en")
                .WithErrorCode("COMMON_VALIDATION_FAILED")
                .WithMessage("PreferredLanguage must be 'hi' or 'en'");
        });
    }
}
