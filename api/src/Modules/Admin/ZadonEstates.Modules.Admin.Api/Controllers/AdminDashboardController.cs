using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZadonEstates.Modules.Admin.Application.Queries.GetDashboardStats;

namespace ZadonEstates.Modules.Admin.Api.Controllers;

/// <summary>
/// Admin dashboard statistics endpoint. ADM-R01, ADM-R07.
/// </summary>
[ApiController]
[Route("api/v1/admin/dashboard")]
[Authorize(Policy = "AdminOnly")] // ADM-R01
public sealed class AdminDashboardController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Get pending listing count, pending KYC count, active listings, total users. (ADM-R07)
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(DashboardStatsDto), 200)]
    public async Task<IActionResult> GetStatsAsync(CancellationToken ct)
    {
        var result = await mediator.Send(new GetDashboardStatsQuery(), ct);
        return Ok(result);
    }
}
