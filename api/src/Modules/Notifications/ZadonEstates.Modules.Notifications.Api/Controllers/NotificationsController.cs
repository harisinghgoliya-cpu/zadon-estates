using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZadonEstates.Modules.Notifications.Application.Commands.MarkAllRead;
using ZadonEstates.Modules.Notifications.Application.Commands.MarkNotificationRead;
using ZadonEstates.Modules.Notifications.Application.DTOs;
using ZadonEstates.Modules.Notifications.Application.Queries.GetMyNotifications;
using ZadonEstates.Modules.Notifications.Application.Queries.GetUnreadCount;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Notifications.Api.Controllers;

/// <summary>
/// In-app notification endpoints.
/// Rules: NTF-R01 to NTF-R07, GEN-API-05, GEN-SEC, LOG-04.
/// All endpoints require authentication (CLAUDE.md §5 default deny).
/// </summary>
[ApiController]
[Route("api/v1/notifications")]
[Authorize] // NTF: all notification endpoints require auth
public sealed class NotificationsController(IMediator mediator) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("UserId claim missing."));

    /// <summary>
    /// Get paginated list of my in-app notifications (cursor-paged).
    /// NTF-R04: InApp cannot be opted out. GEN-API-05: default 20, max 50.
    /// </summary>
    /// <param name="cursor">Optional cursor from previous page (last item Id)</param>
    /// <param name="pageSize">Number of items per page (1–50, default 20)</param>
    /// <param name="ct">Cancellation token</param>
    [HttpGet]
    [ProducesResponseType(typeof(CursorPage<NotificationDto>), 200)]
    public async Task<IActionResult> GetMyNotificationsAsync(
        [FromQuery] Guid? cursor,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(
            new GetMyNotificationsQuery(CurrentUserId, cursor, pageSize), ct);
        return Ok(result);
    }

    /// <summary>
    /// Get unread notification count.
    /// NTF-R07: count is Redis-cached; cache invalidated on new notification or mark-read.
    /// </summary>
    [HttpGet("unread-count")]
    [ProducesResponseType(typeof(UnreadCountResponse), 200)]
    public async Task<IActionResult> GetUnreadCountAsync(CancellationToken ct)
    {
        var count = await mediator.Send(new GetUnreadCountQuery(CurrentUserId), ct);
        return Ok(new UnreadCountResponse(count));
    }

    /// <summary>
    /// Mark a single notification as read. Returns 404 if not found or not owned by caller.
    /// NTF-R07: invalidates Redis unread-count cache.
    /// </summary>
    [HttpPatch("{id:guid}/read")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> MarkReadAsync(Guid id, CancellationToken ct)
    {
        await mediator.Send(new MarkNotificationReadCommand(id, CurrentUserId), ct);
        return NoContent();
    }

    /// <summary>
    /// Mark all notifications as read for the current user.
    /// NTF-R07: invalidates Redis unread-count cache.
    /// </summary>
    [HttpPost("mark-all-read")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> MarkAllReadAsync(CancellationToken ct)
    {
        await mediator.Send(new MarkAllReadCommand(CurrentUserId), ct);
        return NoContent();
    }

    private sealed record UnreadCountResponse(int Count);
}
