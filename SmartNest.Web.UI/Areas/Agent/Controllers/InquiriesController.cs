using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Areas.Agent.Controllers;

[Area("Agent")]
[Authorize(Roles = Roles.Agent)]
public class InquiriesController : Controller
{
    private readonly IInquiryFacade _inquiries;
    public InquiriesController(IInquiryFacade inquiries) => _inquiries = inquiries;

    private string AgentId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // inquiries received on this agent's own properties
    public async Task<IActionResult> Index() => View(await _inquiries.GetReceivedAsync(AgentId));

    [HttpPost]
    public async Task<IActionResult> Reply(int id, string message)
    {
        var r = await _inquiries.ReplyAsync(AgentId, id, message);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return RedirectToAction(nameof(Index));
    }
}
