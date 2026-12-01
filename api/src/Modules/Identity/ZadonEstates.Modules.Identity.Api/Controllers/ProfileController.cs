using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ZadonEstates.Modules.Identity.Application.Commands.UpdateProfile;
using ZadonEstates.Modules.Identity.Application.Queries.GetMyProfile;

namespace ZadonEstates.Modules.Identity.Api.Controllers;

/// <summary>
/// Profile read and update endpoints.
/// Rules: IDN-R05, IDN-T23
/// </summary>
[ApiController]
[Route("api/v1/identity/profile")]
[Authorize] // All profile endpoints require auth
public sealed class ProfileController(IMediator mediator) : ControllerBase
{
    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException());

    /// <summary>Get current user's profile (IDN-R05)</summary>
    [HttpGet]
    [ProducesResponseType(typeof(UserProfileDto), 200)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> GetProfileAsync(CancellationToken ct)
    {
        var result = await mediator.Send(new GetMyProfileQuery(CurrentUserId), ct);
        return Ok(result);
    }

    /// <summary>Update profile (IDN-R05, IDN-T23)</summary>
    [HttpPatch]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]  // COMMON_VALIDATION_FAILED
    [ProducesResponseType(401)]
    [ProducesResponseType(409)]  // COMMON_CONFLICT_VERSION (IDN-T23)
    public async Task<IActionResult> UpdateProfileAsync([FromBody] UpdateProfileRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateProfileCommand(
            CurrentUserId, request.Name, request.PreferredLanguage, request.HomeCityId, request.RowVersion), ct);
        return Ok();
    }
}

public sealed record UpdateProfileRequest(string Name, string PreferredLanguage, Guid HomeCityId, uint RowVersion);
