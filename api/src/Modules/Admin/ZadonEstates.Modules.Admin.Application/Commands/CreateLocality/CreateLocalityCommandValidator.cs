using FluentValidation;

namespace ZadonEstates.Modules.Admin.Application.Commands.CreateLocality;

/// <summary>
/// ADM_CreateLocality_Valid_Passes
/// ADM_CreateLocality_EmptyName_Fails
/// ADM_CreateLocality_EmptyCityId_Fails
/// </summary>
public sealed class CreateLocalityCommandValidator : AbstractValidator<CreateLocalityCommand>
{
    public CreateLocalityCommandValidator()
    {
        RuleFor(x => x.ActorId).NotEmpty();
        RuleFor(x => x.CityId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.NameHi).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Lat).InclusiveBetween(-90, 90);
        RuleFor(x => x.Lng).InclusiveBetween(-180, 180);
    }
}
