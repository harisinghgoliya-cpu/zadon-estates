using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Identity.Application.Queries.GetMyProfile;

// IDN-R05: Get my own profile
public sealed record GetMyProfileQuery(Guid UserId) : IQuery<UserProfileDto>;

public sealed record UserProfileDto(
    Guid Id,
    string Name,
    string PreferredLanguage,
    Guid HomeCityId,
    string Status,
    DateTimeOffset? LastSignedInAt,
    uint RowVersion  // for optimistic concurrency on profile updates
);
