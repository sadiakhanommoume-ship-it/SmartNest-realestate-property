using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Entities.Dtos;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class ProfileController : Controller
{
    private readonly IProfileFacade _profile;
    private readonly IHistoryFacade _history;

    public ProfileController(IProfileFacade profile, IHistoryFacade history)
    {
        _profile = profile;
        _history = history;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // ---------------- My Profile ----------------
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await _profile.GetProfileAsync(UserId);
        if (!result.Success) return NotFound();
        ViewBag.Profile = result.Data;
        return View(new UpdateProfileDto { FullName = result.Data!.FullName, Phone = result.Data.Phone ?? "" });
    }

    [HttpPost]
    public async Task<IActionResult> Index(UpdateProfileDto dto)
    {
        var current = await _profile.GetProfileAsync(UserId);
        ViewBag.Profile = current.Data;
        if (!ModelState.IsValid) return View(dto);

        var r = await _profile.UpdateProfileAsync(UserId, dto);
        if (!r.Success)
        {
            ModelState.AddModelError(string.Empty, r.Message);
            return View(dto);
        }

        // refresh the login cookie so the new name shows at the top straight away
        var claims = User.Claims.Where(c => c.Type != ClaimTypes.Name).ToList();
        claims.Add(new Claim(ClaimTypes.Name, dto.FullName.Trim()));
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        TempData["Success"] = r.Message;
        return RedirectToAction(nameof(Index));
    }

    // ---------------- Change Password ----------------
    [HttpGet]
    public IActionResult ChangePassword() => View(new ChangePasswordDto());

    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        var r = await _profile.ChangePasswordAsync(UserId, dto);
        if (!r.Success)
        {
            ModelState.AddModelError(string.Empty, r.Message);
            return View(new ChangePasswordDto());   // never send passwords back to the page
        }

        await _history.LogAuditAsync(UserId, "ChangePassword", "User", UserId);
        TempData["Success"] = r.Message;
        return RedirectToAction(nameof(ChangePassword));
    }
}
