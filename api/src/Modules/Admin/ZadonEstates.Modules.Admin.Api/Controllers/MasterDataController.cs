using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZadonEstates.Modules.Admin.Application.Commands.CreateCity;
using ZadonEstates.Modules.Admin.Application.Commands.CreateLocality;
using ZadonEstates.Modules.Admin.Application.Queries.GetCities;
using ZadonEstates.Modules.Admin.Application.Queries.GetLocalities;

namespace ZadonEstates.Modules.Admin.Api.Controllers;

/// <summary>
/// Public read endpoints for master data (cities, localities).
/// Admin-only write endpoints for creating cities and localities.
/// ADM-R05: master data managed by Admin only.
/// ADM-R06: ILocalityFacade resolves SRC-R09.
/// </summary>
[ApiController]
public sealed class MasterDataController(IMediator mediator) : ControllerBase
{
    private Guid CurrentAdminId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("UserId claim missing."));

    // ----------------------------------------------------------------
    // Public read endpoints — AllowAnonymous (city/locality data needed for listing search)
    // ----------------------------------------------------------------

    /// <summary>
    /// Get all active cities. [AllowAnonymous] — needed for listing creation and search filters.
    /// </summary>
    [HttpGet("api/v1/master-data/cities")]
    [AllowAnonymous] // ADM-R05: public read
    [ProducesResponseType(typeof(IReadOnlyList<CityDto>), 200)]
    public async Task<IActionResult> GetCitiesAsync(CancellationToken ct)
    {
        var result = await mediator.Send(new GetCitiesQuery(), ct);
        return Ok(result);
    }

    /// <summary>
    /// Get localities for a city. [AllowAnonymous] — needed for listing creation and search filters.
    /// </summary>
    [HttpGet("api/v1/master-data/cities/{cityId:guid}/localities")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<LocalityDto>), 200)]
    public async Task<IActionResult> GetLocalitiesAsync(Guid cityId, CancellationToken ct)
    {
        var result = await mediator.Send(new GetLocalitiesQuery(cityId, null), ct);
        return Ok(result);
    }

    /// <summary>
    /// Suggest localities by search text. [AllowAnonymous] — used for typeahead in listing creation.
    /// ADM-R06: implements ILocalityFacade.SearchLocalitiesAsync via MediatR for search module.
    /// </summary>
    [HttpGet("api/v1/master-data/localities/suggest")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<LocalityDto>), 200)]
    public async Task<IActionResult> SuggestLocalitiesAsync(
        [FromQuery] Guid cityId,
        [FromQuery] string? q,
        CancellationToken ct)
    {
        var result = await mediator.Send(new GetLocalitiesQuery(cityId, q), ct);
        return Ok(result);
    }

    // ----------------------------------------------------------------
    // Admin write endpoints — AdminOnly
    // ----------------------------------------------------------------

    /// <summary>
    /// Create a city. [AdminOnly] (ADM-R01, ADM-R05)
    /// </summary>
    [HttpPost("api/v1/admin/master-data/cities")]
    [Authorize(Policy = "AdminOnly")] // ADM-R01
    [ProducesResponseType(typeof(CityDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> CreateCityAsync(
        [FromBody] CreateCityRequest request,
        CancellationToken ct)
    {
        var dto = await mediator.Send(
            new CreateCityCommand(CurrentAdminId, request.Name, request.NameHi, request.Lat, request.Lng, request.PinCodePrefix), ct);
        return CreatedAtAction(nameof(GetCitiesAsync), dto);
    }

    /// <summary>
    /// Create a locality. [AdminOnly] (ADM-R01, ADM-R05)
    /// </summary>
    [HttpPost("api/v1/admin/master-data/localities")]
    [Authorize(Policy = "AdminOnly")] // ADM-R01
    [ProducesResponseType(typeof(LocalityDto), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)] // city not found
    public async Task<IActionResult> CreateLocalityAsync(
        [FromBody] CreateLocalityRequest request,
        CancellationToken ct)
    {
        var dto = await mediator.Send(
            new CreateLocalityCommand(CurrentAdminId, request.CityId, request.Name, request.NameHi, request.Lat, request.Lng), ct);
        return CreatedAtAction(nameof(GetLocalitiesAsync), new { cityId = dto.CityId }, dto);
    }

    public sealed record CreateCityRequest(string Name, string NameHi, double Lat, double Lng, string PinCodePrefix);
    public sealed record CreateLocalityRequest(Guid CityId, string Name, string NameHi, double Lat, double Lng);
}
