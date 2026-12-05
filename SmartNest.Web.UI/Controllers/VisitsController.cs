using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Entities.Dtos;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Controllers;

[Authorize(Roles = Roles.User)]
public class VisitsController : Controller
{
    private readonly IVisitFacade _visits;
    public VisitsController(IVisitFacade visits) => _visits = visits;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index() => View(await _visits.GetMineAsync(UserId));

    [HttpPost]
    [ActionName("Request")]
    public async Task<IActionResult> RequestVisit(VisitRequestDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Please check the date.";
            return RedirectToAction("Details", "Property", new { id = dto.PropertyId });
        }

        var r = await _visits.RequestAsync(UserId, dto);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return r.Success ? RedirectToAction(nameof(Index)) : RedirectToAction("Details", "Property", new { id = dto.PropertyId });
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        var r = await _visits.CancelMineAsync(UserId, id);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return RedirectToAction(nameof(Index));
    }
}
