using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZadonEstates.Modules.Leads.Application.Commands.CreateLead;
using ZadonEstates.Modules.Leads.Application.Commands.UpdateLeadStatus;
using ZadonEstates.Modules.Leads.Application.DTOs;
using ZadonEstates.Modules.Leads.Application.Queries.GetListingLeads;
using ZadonEstates.Modules.Leads.Application.Queries.GetMyLeads;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Leads.Api.Controllers;

/// <summary>
/// Leads endpoints.
/// Rules: LDS-R01 to LDS-R09, GEN-API-05, GEN-API-07, GEN-API-09, GEN-SEC.
/// </summary>
[ApiController]
[Route("api/v1/leads")]
[Authorize] // LDS-R01: all endpoints require authentication (CLAUDE.md §5)
public sealed class LeadsController(IMediator mediator) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("UserId claim missing."));

    /// <summary>
    /// Create a lead on an Active listing. (LDS-R01)
    /// Returns the existing lead if one is already active for this buyer+listing pair (LDS-R03).
    /// </summary>
    /// <returns>201 Created with LeadDto, or 200 OK with existing LeadDto.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(LeadDto), 201)]
    [ProducesResponseType(typeof(LeadDto), 200)]
    [ProducesResponseType(400)] // COMMON_VALIDATION_FAILED
    [ProducesResponseType(404)] // Listing not found or not Active
    [ProducesResponseType(422)] // LDS_SELF_LEAD_NOT_ALLOWED
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateLeadRequest req,
        CancellationToken ct)
    {
        // Bind ActorId from JWT, not request body (GEN-API-07)
        var command = new CreateLeadCommand(req.ListingId, CurrentUserId, req.Message);
        var dto = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(MyLeadsAsync), dto);
    }

    /// <summary>
    /// Get the authenticated buyer's own leads. (LDS-R09: cursor pagination)
    /// </summary>
    [HttpGet("my")]
    [ProducesResponseType(typeof(CursorPage<LeadDto>), 200)]
    public async Task<IActionResult> MyLeadsAsync(
        [FromQuery] Guid? cursor,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetMyLeadsQuery(CurrentUserId, cursor, pageSize), ct);
        return Ok(result);
    }

    /// <summary>
    /// Get all leads for a listing — seller/agent view. (LDS-R05, LDS-R09)
    /// </summary>
    [HttpGet("listing/{listingId:guid}")]
    [ProducesResponseType(typeof(CursorPage<LeadDto>), 200)]
    [ProducesResponseType(403)] // Not owner/agent
    [ProducesResponseType(404)] // Listing not found
    public async Task<IActionResult> ListingLeadsAsync(
        Guid listingId,
        [FromQuery] Guid? cursor,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(
            new GetListingLeadsQuery(listingId, CurrentUserId, cursor, pageSize), ct);
        return Ok(result);
    }

    /// <summary>
    /// Update lead status (MarkContacted / Qualify / Close). (LDS-R04, LDS-R05)
    /// Only the listing owner or assigned agent can call this.
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)] // LDS-R05: not owner/agent
    [ProducesResponseType(404)] // Lead not found
    [ProducesResponseType(409)] // LDS_INVALID_STATE_TRANSITION
    public async Task<IActionResult> UpdateStatusAsync(
        Guid id,
        [FromBody] UpdateLeadStatusRequest req,
        CancellationToken ct)
    {
        var command = new UpdateLeadStatusCommand(id, CurrentUserId, req.Action, req.Note);
        await mediator.Send(command, ct);
        return NoContent();
    }
}

// Request models (thin — no business rules, just binding)

/// <summary>Request body for POST /api/v1/leads.</summary>
public sealed record CreateLeadRequest(Guid ListingId, string? Message);

/// <summary>Request body for PATCH /api/v1/leads/{id}/status.</summary>
public sealed record UpdateLeadStatusRequest(LeadStatusAction Action, string? Note);
