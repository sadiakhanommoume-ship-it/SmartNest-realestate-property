using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Controllers;

[Authorize(Roles = Roles.User)]
public class FavoritesController : Controller
{
    private readonly IFavoriteFacade _favorites;
    public FavoritesController(IFavoriteFacade favorites) => _favorites = favorites;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Get All (only the User's own)
    public async Task<IActionResult> Index() => View(await _favorites.GetMineAsync(UserId));

    [HttpPost]
    public async Task<IActionResult> Add(int propertyId, string? returnUrl)
    {
        var r = await _favorites.AddAsync(UserId, propertyId);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return Back(returnUrl, propertyId);
    }

    [HttpPost]
    public async Task<IActionResult> Remove(int propertyId, string? returnUrl)
    {
        var r = await _favorites.RemoveAsync(UserId, propertyId);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return Back(returnUrl, propertyId);
    }

    private IActionResult Back(string? returnUrl, int propertyId) =>
        !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? Redirect(returnUrl)
            : RedirectToAction("Details", "Property", new { id = propertyId });
}
