using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZadonEstates.Modules.Search.Application.Queries.SearchListings;

namespace ZadonEstates.Modules.Search.Api.Controllers;

/// <summary>
/// Search endpoints — public (no auth required).
/// SRC-R01..R05, SRC-R07, SRC-R08.
/// </summary>
[ApiController]
[Route("api/v1/search")]
public sealed class SearchController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Search active listings with filters. (SRC-R01..R05)
    /// No auth required — public search endpoint. (GEN-API: AllowAnonymous with reason)
    /// SRC-R08: results never contain phone, email, exact address, KYC data.
    /// </summary>
    [HttpGet("listings")]
    [AllowAnonymous] // Public search — no auth required (SRC-R01: returns only Active listings)
    [ProducesResponseType(typeof(SearchResultsDto), 200)]
    [ProducesResponseType(400)] // COMMON_VALIDATION_FAILED
    public async Task<IActionResult> SearchListingsAsync(
        [FromQuery] string? q,
        [FromQuery] string? cityId,
        [FromQuery] string? localityId,
        [FromQuery] string[]? types,
        [FromQuery] long? priceMin,
        [FromQuery] long? priceMax,
        [FromQuery] decimal? areaMin,
        [FromQuery] decimal? areaMax,
        [FromQuery] string sortBy = "relevance",
        [FromQuery] string? cursor = null,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = new SearchListingsQuery(
            q, cityId, localityId, types,
            priceMin, priceMax,
            areaMin, areaMax,
            sortBy, cursor, pageSize);

        var result = await mediator.Send(query, ct);
        return Ok(result);
    }

    /// <summary>
    /// Locality autocomplete stub. (SRC-R07 — deferred to Sprint 4)
    /// No auth required — public endpoint.
    /// </summary>
    [HttpGet("localities/suggest")]
    [AllowAnonymous] // Public autocomplete
    [ProducesResponseType(200)]
    public IActionResult SuggestLocalities([FromQuery] string? q)
    {
        // TODO SPRINT4: wire master data for locality autocomplete (SRC-R07)
        _ = q; // parameter reserved for Sprint 4
        return Ok(new { items = Array.Empty<object>() });
    }
}
