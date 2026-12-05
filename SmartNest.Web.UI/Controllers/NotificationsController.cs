using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Facade.Interfaces;

namespace SmartNest.Web.UI.Controllers;

// Any logged-in person (User, Agent, Admin) has notifications
[Authorize]
public class NotificationsController : Controller
{
    private readonly INotificationFacade _notifications;
    public NotificationsController(INotificationFacade notifications) => _notifications = notifications;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index() => View(await _notifications.GetMineAsync(UserId));

    [HttpPost]
    public async Task<IActionResult> MarkRead(int id)
    {
        await _notifications.MarkReadAsync(UserId, id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> MarkAllRead()
    {
        var r = await _notifications.MarkAllReadAsync(UserId);
        TempData["Success"] = r.Message;
        return RedirectToAction(nameof(Index));
    }
}
