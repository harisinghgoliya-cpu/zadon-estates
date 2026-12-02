using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Identity.Application.Commands.UpdateProfile;

// IDN-R05: Profile update
public sealed record UpdateProfileCommand(
    Guid UserId,
    string Name,
    string PreferredLanguage,
    Guid HomeCityId,
    uint RowVersion   // IDN-T23: optimistic concurrency
) : ICommand;
