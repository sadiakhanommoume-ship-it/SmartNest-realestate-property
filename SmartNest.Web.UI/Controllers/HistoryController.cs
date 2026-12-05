using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Controllers;

// The properties a User has opened (own history only)
[Authorize(Roles = Roles.User)]
public class HistoryController : Controller
{
    private readonly IPropertyDetailFacade _details;
    public HistoryController(IPropertyDetailFacade details) => _details = details;

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        return View(await _details.GetViewHistoryAsync(userId));
    }
}
