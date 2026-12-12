using BinusMarketplace.Api.Features.Notifications.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinusMarketplace.Api.Features.Notifications.Controllers;

[ApiController, Authorize, Route("api/v1/notifications")]
public class NotificationsController(INotificationService notifications) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<NotificationListDto>> Get() => Ok(await notifications.GetMineAsync());

    [HttpPost("read-all")]
    public async Task<IActionResult> ReadAll()
    {
        await notifications.MarkAllReadAsync();
        return NoContent();
    }
}
