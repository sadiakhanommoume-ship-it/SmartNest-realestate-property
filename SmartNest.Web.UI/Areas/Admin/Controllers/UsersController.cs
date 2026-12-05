using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class UsersController : Controller
{
    private readonly IAdminFacade _admin;
    public UsersController(IAdminFacade admin) => _admin = admin;

    private string AdminId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Get All  (?role=User / Agent / Admin, ?blocked=true)
    public async Task<IActionResult> Index(string? role, bool blocked = false)
    {
        ViewBag.Role = role;
        ViewBag.Blocked = blocked;
        ViewBag.Heading = blocked ? "Blocked Accounts"
                        : role == "User" ? "Buyers & Renters"
                        : role == "Agent" ? "Agents / Owners"
                        : role == "Admin" ? "Administrators"
                        : "All Users";

        var result = await _admin.GetUsersAsync(role, blocked);
        return View(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Block(string id, string? role, bool blocked = false)
    {
        var r = await _admin.SetBlockedAsync(id, AdminId, true);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return RedirectToAction(nameof(Index), new { role, blocked });
    }

    [HttpPost]
    public async Task<IActionResult> Unblock(string id, string? role, bool blocked = false)
    {
        var r = await _admin.SetBlockedAsync(id, AdminId, false);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return RedirectToAction(nameof(Index), new { role, blocked });
    }
}
