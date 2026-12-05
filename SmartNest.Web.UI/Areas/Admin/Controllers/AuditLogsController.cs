using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class AuditLogsController : Controller
{
    private readonly IHistoryFacade _history;
    public AuditLogsController(IHistoryFacade history) => _history = history;

    // the latest 100 important actions
    public async Task<IActionResult> Index() => View(await _history.GetAuditLogsAsync(100));
}
