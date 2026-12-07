using BinusMarketplace.Api.Dtos;
using BinusMarketplace.Api.Security;
using BinusMarketplace.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinusMarketplace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/notifications")]
public class NotificationsController : ControllerBase
{
    private readonly NotificationService _notifications;

    public NotificationsController(NotificationService notifications)
    {
        _notifications = notifications;
    }

    [HttpGet]
    public async Task<ActionResult<NotificationListResponse>> GetAll(CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        var result = await _notifications.GetMyNotificationsAsync(userId, cancellationToken);
        return Ok(result);
    }

    [HttpPatch("{id}/read")]
    public async Task<IActionResult> MarkRead(string id, CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        await _notifications.MarkReadAsync(id, userId, cancellationToken);
        return Ok(new { message = "Notifikasi ditandai sudah dibaca." });
    }
}
