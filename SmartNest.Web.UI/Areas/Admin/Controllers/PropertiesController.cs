using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Entities.Enums;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class PropertiesController : Controller
{
    private readonly IAdminFacade _admin;
    private readonly IHistoryFacade _history;

    public PropertiesController(IAdminFacade admin, IHistoryFacade history)
    {
        _admin = admin;
        _history = history;
    }

    private string AdminId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Get All  (optional filter: ?status=Pending / Approved / Rejected)
    public async Task<IActionResult> Index(PropertyStatus? status)
    {
        ViewBag.Status = status;
        var result = await _admin.GetAllPropertiesAsync(status);
        return View(result.Data);
    }

    // Deleted (soft-deleted) properties - read only
    public async Task<IActionResult> Deleted()
    {
        var result = await _admin.GetDeletedPropertiesAsync();
        return View(result.Data);
    }

    // Pending list (the Admin's main work)
    public async Task<IActionResult> Pending()
    {
        var result = await _admin.GetPendingPropertiesAsync();
        return View(result.Data);
    }

    // Get By Id
    public async Task<IActionResult> Details(int id)
    {
        var result = await _admin.GetPropertyByIdAsync(id);
        if (!result.Success) return NotFound();
        ViewBag.History = await _history.GetStatusHistoryAsync(id);   // who changed the status and when
        return View(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Approve(int id)
    {
        var r = await _admin.ApproveAsync(id, AdminId);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return RedirectToAction(nameof(Pending));
    }

    [HttpPost]
    public async Task<IActionResult> Reject(int id, string reason)
    {
        var r = await _admin.RejectAsync(id, reason, AdminId);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return r.Success ? RedirectToAction(nameof(Pending)) : RedirectToAction(nameof(Details), new { id });
    }

    // Soft delete
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await _admin.DeletePropertyAsync(id, AdminId);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return RedirectToAction(nameof(Index));
    }
}
