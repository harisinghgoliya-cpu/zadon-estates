using FluentValidation;
using System.Text.RegularExpressions;

namespace ZadonEstates.Modules.Identity.Application.Commands.UpdateProfile;

public sealed class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
{
    // IDN-R05: letters, spaces, . ' — Unicode scripts (Hindi Devanagari included)
    private static readonly Regex NameRegex = new(@"^[\p{L}\p{M}\s.']{2,60}$", RegexOptions.Compiled);

    public UpdateProfileCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Name)
            .NotEmpty()
            .Matches(NameRegex)
            .WithErrorCode("COMMON_VALIDATION_FAILED")
            .WithMessage("Name must be 2–60 characters (letters, spaces, . or ')");
        RuleFor(x => x.PreferredLanguage)
            .Must(l => l is "hi" or "en")
            .WithErrorCode("COMMON_VALIDATION_FAILED")
            .WithMessage("Preferred language must be 'hi' or 'en'");
        RuleFor(x => x.HomeCityId).NotEmpty();
    }
}
