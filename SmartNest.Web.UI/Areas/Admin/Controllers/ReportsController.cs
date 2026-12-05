using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Entities.Enums;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class ReportsController : Controller
{
    private readonly IReportFacade _reports;
    public ReportsController(IReportFacade reports) => _reports = reports;

    // Get All (filter: ?status=Open / Reviewed / Dismissed)
    public async Task<IActionResult> Index(ReportStatus? status)
    {
        ViewBag.Status = status;
        return View(await _reports.GetAllAsync(status));
    }

    [HttpPost]
    public async Task<IActionResult> Review(int id, ReportStatus status)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var r = await _reports.ReviewAsync(adminId, id, status);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return RedirectToAction(nameof(Index));
    }
}
