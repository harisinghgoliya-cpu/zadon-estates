using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZadonEstates.Modules.Admin.Application.Commands.AdminApproveListing;
using ZadonEstates.Modules.Admin.Application.Commands.AdminRejectListing;
using ZadonEstates.Modules.Admin.Application.Queries.GetPendingListings;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Admin.Api.Controllers;

/// <summary>
/// Admin endpoints for listing moderation.
/// ADM-R01: AdminOnly policy. ADM-R02: reason required. ADM-R03: approve/reject via MediatR.
/// </summary>
[ApiController]
[Route("api/v1/admin/listings")]
[Authorize(Policy = "AdminOnly")] // ADM-R01
public sealed class AdminListingsController(IMediator mediator) : ControllerBase
{
    private Guid CurrentAdminId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("UserId claim missing."));

    /// <summary>
    /// Get listings pending admin review. (ADM-R03, ADM-R07)
    /// </summary>
    [HttpGet("pending")]
    [ProducesResponseType(typeof(CursorPage<PendingListingDto>), 200)]
    public async Task<IActionResult> GetPendingListingsAsync(
        [FromQuery] Guid? cursor,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetPendingListingsQuery(cursor, pageSize), ct);
        return Ok(result);
    }

    /// <summary>
    /// Approve a PendingReview listing → Active. (ADM-R01, ADM-R02, ADM-R03)
    /// </summary>
    [HttpPost("{id:guid}/approve")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> ApproveListingAsync(
        Guid id,
        [FromBody] AdminActionRequest request,
        CancellationToken ct)
    {
        await mediator.Send(new AdminApproveListingCommand(id, CurrentAdminId, request.Reason), ct);
        return NoContent();
    }

    /// <summary>
    /// Reject a PendingReview listing → Draft with reason. (ADM-R01, ADM-R02, ADM-R03)
    /// </summary>
    [HttpPost("{id:guid}/reject")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> RejectListingAsync(
        Guid id,
        [FromBody] AdminActionRequest request,
        CancellationToken ct)
    {
        await mediator.Send(new AdminRejectListingCommand(id, CurrentAdminId, request.Reason), ct);
        return NoContent();
    }

    /// <summary>Reason is mandatory for all admin actions (ADM-R02).</summary>
    public sealed record AdminActionRequest(string Reason);
}
