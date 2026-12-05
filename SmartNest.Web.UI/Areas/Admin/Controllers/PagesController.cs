using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class PagesController : Controller
{
    private readonly IAdminFacade _admin;
    public PagesController(IAdminFacade admin) => _admin = admin;

    // Reports & Analytics -> System Summary
    public async Task<IActionResult> Summary() => View((await _admin.GetDashboardAsync()).Data);

    // AI Management: these pages are filled in the AI step
    public IActionResult AiUsage()
    {
        ViewBag.Heading = "AI Usage Overview";
        ViewBag.Text = "This page will show hourly request limits (20 smart searches and 10 description requests per user), API availability and per-feature usage, without showing personal data or the API key.";
        return View("Coming");
    }

    public IActionResult AiLogs()
    {
        ViewBag.Heading = "AI Request Logs";
        ViewBag.Text = "This page will list AI searches, generated descriptions and recommendations (tables AiSearchLogs, AiDescriptionLogs, AiRecommendations) with status and time. API keys and contact details are never stored in these logs.";
        return View("Coming");
    }
}
