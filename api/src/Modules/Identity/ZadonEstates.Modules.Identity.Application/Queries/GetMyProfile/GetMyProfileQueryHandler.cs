using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Modules.Identity.Application.Queries.GetMyProfile;

// IDN-R05: read-only profile fetch — no audit required
internal sealed class GetMyProfileQueryHandler(IUserRepository userRepo)
    : IQueryHandler<GetMyProfileQuery, UserProfileDto>
{
    public async Task<UserProfileDto> Handle(GetMyProfileQuery request, CancellationToken ct)
    {
        var user = await userRepo.FindByIdAsync(request.UserId, ct)
            ?? throw new NotFoundException("User not found.");

        return new UserProfileDto(
            user.Id,
            user.Name,
            user.PreferredLanguage,
            user.HomeCityId,
            user.Status.ToString(),
            user.LastSignedInAt,
            user.RowVersion);
    }
}
