using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class DashboardController : Controller
{
    private readonly IAdminFacade _admin;
    private readonly IHistoryFacade _history;

    public DashboardController(IAdminFacade admin, IHistoryFacade history)
    {
        _admin = admin;
        _history = history;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _admin.GetDashboardAsync();
        ViewBag.Recent = await _history.GetAuditLogsAsync(5);   // "Recent Admin Activity"
        return View(result.Data);
    }
}
