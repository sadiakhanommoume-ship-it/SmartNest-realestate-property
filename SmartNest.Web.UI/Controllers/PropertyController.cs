using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Controllers;

// Public property details page (a Guest can open it, but contact details are hidden)
public class PropertyController : Controller
{
    private readonly IPropertyDetailFacade _details;
    public PropertyController(IPropertyDetailFacade details) => _details = details;

    public async Task<IActionResult> Details(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);   // null for a Guest
        var isUser = User.IsInRole(Roles.User);

        var result = await _details.GetDetailAsync(id, userId, isUser);
        if (!result.Success) return NotFound();
        return View(result.Data);
    }
}
