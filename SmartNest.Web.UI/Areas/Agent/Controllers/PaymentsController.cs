using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Entities.Enums;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Areas.Agent.Controllers;

[Area("Agent")]
[Authorize(Roles = Roles.Agent)]
public class PaymentsController : Controller
{
    private readonly IAgentFacade _agent;
    public PaymentsController(IAgentFacade agent) => _agent = agent;

    private string AgentId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Get All: every fee this agent was charged
    public async Task<IActionResult> Index()
    {
        var result = await _agent.GetMyPaymentsAsync(AgentId);
        return View(result.Data);
    }

    // Get By Id: the "Pay the listing fee" page
    [HttpGet]
    public async Task<IActionResult> Pay(int id)
    {
        var result = await _agent.GetPaymentAsync(AgentId, id);
        if (!result.Success) return NotFound();

        if (result.Data!.Status == PaymentStatus.Paid)
        {
            TempData["Success"] = "This fee is already paid.";
            return RedirectToAction("Index", "Dashboard");
        }
        return View(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> PayConfirmed(int id)
    {
        var result = await _agent.PayAsync(AgentId, id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction("Index", "Dashboard");
    }
}
