using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ZadonEstates.Modules.Verification.Application.Commands.SubmitKyc;
using ZadonEstates.Modules.Verification.Application.DTOs;
using ZadonEstates.Modules.Verification.Application.Queries.GetKycDocumentUrl;
using ZadonEstates.Modules.Verification.Application.Queries.GetMyKycStatus;

namespace ZadonEstates.Modules.Verification.Api.Controllers;

/// <summary>
/// KYC document submission and status endpoints.
/// Rules: VER-R02, VER-R03, VER-R04, VER-R05, VER-R06, VER-R07, VER-R08, VER-R09, VER-R10
/// </summary>
[ApiController]
[Route("api/v1/verification")]
[Authorize] // GEN-API: default is deny; every endpoint declares its policy
public sealed class VerificationController(IMediator mediator) : ControllerBase
{
    private Guid CurrentUserId => Guid.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException());

    /// <summary>
    /// Submit KYC documents for review. Accepts multipart/form-data for document uploads.
    /// Rules: VER-R02, VER-R03, VER-R06
    /// VER-R10: request is logged at handler level with IDs only (never PAN/Aadhaar).
    /// </summary>
    [HttpPost("kyc")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]   // COMMON_VALIDATION_FAILED (invalid PAN format, etc.)
    [ProducesResponseType(401)]
    [ProducesResponseType(422)]   // VER_ALREADY_VERIFIED
    public async Task<IActionResult> SubmitKycAsync(
        [FromForm] SubmitKycRequest request,
        CancellationToken ct)
    {
        var command = new SubmitKycCommand(
            ActorId: CurrentUserId,
            DigiLockerReference: request.DigiLockerReference,
            AadhaarLastFour: request.AadhaarLastFour,
            Pan: request.Pan,
            ReraNumber: request.ReraNumber,
            AadhaarDoc: request.AadhaarDoc?.OpenReadStream(),
            AadhaarDocFileName: request.AadhaarDoc?.FileName,
            PanDoc: request.PanDoc?.OpenReadStream(),
            PanDocFileName: request.PanDoc?.FileName
        );

        await mediator.Send(command, ct);
        return Ok();
    }

    /// <summary>
    /// Get current user's KYC status.
    /// VER-R10: never exposes PAN or Aadhaar values; shows only last-4 and booleans.
    /// </summary>
    [HttpGet("kyc/status")]
    [ProducesResponseType(typeof(KycStatusDto), 200)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> GetKycStatusAsync(CancellationToken ct)
    {
        var result = await mediator.Send(new GetMyKycStatusQuery(CurrentUserId), ct);
        return Ok(result);
    }

    /// <summary>
    /// Get a 5-minute signed URL for a KYC document on a specific record.
    /// VER-R07: documents served only via short-lived signed URLs.
    /// VER-R08: every access is audited.
    /// VER-R10: URL is never logged.
    /// </summary>
    /// <param name="recordId">KycRecord ID (from kyc/status response)</param>
    /// <param name="docType">"aadhaar" or "pan"</param>
    /// <param name="ct"></param>
    [HttpGet("kyc/document/{recordId}/{docType}")]
    [ProducesResponseType(typeof(DocumentUrlResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]   // document not found / not owned by caller
    public async Task<IActionResult> GetDocumentUrlAsync(Guid recordId, string docType, CancellationToken ct)
    {
        var uri = await mediator.Send(
            new GetKycDocumentUrlQuery(CurrentUserId, recordId, docType), ct);

        // LOG-04: return URL to client but never log it; wrap in a DTO
        return Ok(new DocumentUrlResponse(uri.ToString()));
    }
}

// Request model for multipart/form-data KYC submission
public sealed record SubmitKycRequest(
    string DigiLockerReference,
    string AadhaarLastFour,
    string Pan,
    string? ReraNumber,
    IFormFile? AadhaarDoc,
    IFormFile? PanDoc
);

public sealed record DocumentUrlResponse(string Url);
