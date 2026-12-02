using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ZadonEstates.Modules.Listings.Application.Commands.CreateListing;
using ZadonEstates.Modules.Listings.Application.Commands.DeactivateListing;
using ZadonEstates.Modules.Listings.Application.Commands.ReactivateListing;
using ZadonEstates.Modules.Listings.Application.Commands.SubmitForReview;
using ZadonEstates.Modules.Listings.Application.Commands.UpdateListing;
using ZadonEstates.Modules.Listings.Application.Commands.UploadListingPhoto;
using ZadonEstates.Modules.Listings.Application.DTOs;
using ZadonEstates.Modules.Listings.Application.Queries.GetListingById;
using ZadonEstates.Modules.Listings.Application.Queries.GetMyListings;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Api.Controllers;

/// <summary>
/// Listing CRUD and state machine endpoints.
/// Rules: LST-R01 to LST-R14, GEN-API-05, GEN-API-07, GEN-SEC-04.
/// </summary>
[ApiController]
[Route("api/v1/listings")]
[Authorize] // Default deny (CLAUDE.md §5)
public sealed class ListingsController(IMediator mediator) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("UserId claim missing."));

    /// <summary>
    /// Create a new listing in Draft state. (LST-T01)
    /// </summary>
    /// <returns>Listing ID (UUID)</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), 201)]
    [ProducesResponseType(400)] // COMMON_VALIDATION_FAILED
    [ProducesResponseType(422)] // LST_ACTIVE_LIMIT_REACHED
    public async Task<IActionResult> CreateListingAsync(
        [FromBody] CreateListingCommand command,
        CancellationToken ct)
    {
        // Bind the OwnerId from the JWT, not the request body (GEN-API-07)
        var correctedCommand = command with { OwnerId = CurrentUserId };
        var id = await mediator.Send(correctedCommand, ct);
        return CreatedAtAction(nameof(GetListingAsync), new { id }, id);
    }

    /// <summary>
    /// Get paginated list of your own listings. (GEN-API-05)
    /// </summary>
    [HttpGet("mine")]
    [ProducesResponseType(typeof(CursorPage<ListingSummaryDto>), 200)]
    public async Task<IActionResult> GetMyListingsAsync(
        [FromQuery] Guid? cursor,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetMyListingsQuery(CurrentUserId, cursor, pageSize), ct);
        return Ok(result);
    }

    /// <summary>
    /// Get listing detail with signed photo URLs. (GEN-SEC-04, GEN-API-09)
    /// Public users can view Active listings; owners can view their own drafts/pending.
    /// </summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous] // Reason: public listings are viewable by unauthenticated users — auth optional for owner drafts
    [ProducesResponseType(typeof(ListingDetailDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetListingAsync(Guid id, CancellationToken ct)
    {
        var actorId = User.Identity?.IsAuthenticated == true ? CurrentUserId : (Guid?)null;
        var result = await mediator.Send(new GetListingByIdQuery(id, actorId), ct);
        return Ok(result);
    }

    /// <summary>
    /// Update listing fields. (LST-R10)
    /// Draft/PendingReview: full update. Active: description + price only.
    /// </summary>
    [HttpPatch("{id:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)] // LST_INVALID_STATE_TRANSITION
    public async Task<IActionResult> UpdateListingAsync(
        Guid id,
        [FromBody] UpdateListingCommand command,
        CancellationToken ct)
    {
        var correctedCommand = command with { ListingId = id, UserId = CurrentUserId };
        await mediator.Send(correctedCommand, ct);
        return NoContent();
    }

    /// <summary>
    /// Submit Draft listing for admin review. (LST-T07)
    /// </summary>
    [HttpPost("{id:guid}/submit")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)] // LST_INVALID_STATE_TRANSITION
    [ProducesResponseType(422)] // LST_INSUFFICIENT_PHOTOS
    public async Task<IActionResult> SubmitForReviewAsync(Guid id, CancellationToken ct)
    {
        await mediator.Send(new SubmitForReviewCommand(id, CurrentUserId), ct);
        return NoContent();
    }

    /// <summary>
    /// Upload a photo for a listing. (LST-R14, LST-T05)
    /// Owner only; listing must be in Draft or PendingReview.
    /// </summary>
    [HttpPost("{id:guid}/photos")]
    [Authorize]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(UploadListingPhotoResultDto), 201)]
    [ProducesResponseType(400)] // LST_INVALID_PHOTO_TYPE
    [ProducesResponseType(404)] // Listing not found
    [ProducesResponseType(422)] // LST_MAX_PHOTOS_EXCEEDED
    public async Task<IActionResult> UploadPhotoAsync(
        Guid id,
        IFormFile photo,
        [FromForm] int sortOrder = 0,
        CancellationToken ct = default)
    {
        var actorId = CurrentUserId;
        using var stream = photo.OpenReadStream();
        var cmd = new UploadListingPhotoCommand(id, actorId, stream, photo.FileName, photo.ContentType, sortOrder);
        var result = await mediator.Send(cmd, ct);
        return Created($"/api/v1/listings/{id}/photos/{result.PhotoId}", result);
    }

    /// <summary>
    /// Delete a photo from a listing. — full implementation in Sprint 2.5.
    /// </summary>
    [HttpDelete("{id:guid}/photos/{photoId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public IActionResult DeletePhotoAsync(Guid id, Guid photoId)
    {
        return StatusCode(501, new { message = $"Photo delete {photoId} from listing {id} — implementation in Sprint 2.5." });
    }

    /// <summary>
    /// Deactivate an Active listing → Inactive. (LST-T10)
    /// </summary>
    [HttpPost("{id:guid}/deactivate")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> DeactivateListingAsync(Guid id, CancellationToken ct)
    {
        await mediator.Send(new DeactivateListingCommand(id, CurrentUserId), ct);
        return NoContent();
    }

    /// <summary>
    /// Reactivate an Inactive listing → Active. (LST-T11)
    /// </summary>
    [HttpPost("{id:guid}/reactivate")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> ReactivateListingAsync(Guid id, CancellationToken ct)
    {
        await mediator.Send(new ReactivateListingCommand(id, CurrentUserId), ct);
        return NoContent();
    }
}
