using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Entities.Enums;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Areas.Agent.Controllers;

[Area("Agent")]
[Authorize(Roles = Roles.Agent)]
public class VisitsController : Controller
{
    private readonly IVisitFacade _visits;
    public VisitsController(IVisitFacade visits) => _visits = visits;

    private string AgentId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index() => View(await _visits.GetReceivedAsync(AgentId));

    [HttpPost]
    public async Task<IActionResult> Confirm(int id)
    {
        var r = await _visits.UpdateStatusAsync(AgentId, id, VisitStatus.Confirmed);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        var r = await _visits.UpdateStatusAsync(AgentId, id, VisitStatus.Cancelled);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return RedirectToAction(nameof(Index));
    }
}
