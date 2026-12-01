using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZadonEstates.Modules.Listings.Application.Commands.ApproveListing;
using ZadonEstates.Modules.Listings.Application.Commands.RejectListing;
using ZadonEstates.Modules.Listings.Application.DTOs;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Api.Controllers;

/// <summary>
/// Admin endpoints for listing moderation.
/// Rules: LST-R12, LST-R13, LST-T08, LST-T09.
/// </summary>
[ApiController]
[Route("api/v1/admin/listings")]
[Authorize(Roles = "Admin,Moderator")] // PERM: only admins and moderators
public sealed class AdminListingsController(IMediator mediator) : ControllerBase
{
    private Guid CurrentAdminId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("UserId claim missing."));

    /// <summary>
    /// Get listings pending review (admin queue). (LST-R12)
    /// Full implementation requires GetPendingReviewQuery — Sprint 2.5.
    /// </summary>
    [HttpGet("pending")]
    [ProducesResponseType(typeof(CursorPage<ListingSummaryDto>), 200)]
    public IActionResult GetPendingReviewAsync()
    {
        return StatusCode(501, new { message = "Admin review queue — implementation in Sprint 2.5." });
    }

    /// <summary>
    /// Approve a PendingReview listing → Active. (LST-R12, LST-T08)
    /// </summary>
    [HttpPost("{id:guid}/approve")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)] // LST_INVALID_STATE_TRANSITION
    public async Task<IActionResult> ApproveListingAsync(Guid id, CancellationToken ct)
    {
        await mediator.Send(new ApproveListingCommand(id, CurrentAdminId), ct);
        return NoContent();
    }

    /// <summary>
    /// Reject a PendingReview listing → Draft with reason. (LST-R13, LST-T09)
    /// </summary>
    [HttpPost("{id:guid}/reject")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> RejectListingAsync(
        Guid id,
        [FromBody] RejectRequest request,
        CancellationToken ct)
    {
        await mediator.Send(new RejectListingCommand(id, CurrentAdminId, request.Reason), ct);
        return NoContent();
    }

    public sealed record RejectRequest(string Reason);
}
