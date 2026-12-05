using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;
using SmartNest.Web.UI.Models;

namespace SmartNest.Web.UI.Areas.Agent.Controllers;

[Area("Agent")]
[Authorize(Roles = Roles.Agent)]
public class DashboardController : Controller
{
    private readonly IAgentFacade _agent;
    public DashboardController(IAgentFacade agent) => _agent = agent;

    private string AgentId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Dashboard numbers + "My properties" list (Get All)
    public async Task<IActionResult> Index()
    {
        var stats = await _agent.GetDashboardAsync(AgentId);
        var list = await _agent.GetMyPropertiesAsync(AgentId);
        return View(new AgentDashboardViewModel { Stats = stats.Data!, Properties = list.Data! });
    }
}
