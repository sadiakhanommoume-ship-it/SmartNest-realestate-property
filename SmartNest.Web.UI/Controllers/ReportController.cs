using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Entities.Dtos;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Controllers;

// A User reports a fake or spam listing
[Authorize(Roles = Roles.User)]
public class ReportController : Controller
{
    private readonly IReportFacade _reports;
    public ReportController(IReportFacade reports) => _reports = reports;

    [HttpPost]
    public async Task<IActionResult> Create(ReportCreateDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please choose a reason for the report.";
            return RedirectToAction("Details", "Property", new { id = dto.PropertyId });
        }

        var r = await _reports.CreateAsync(userId, dto);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return RedirectToAction("Details", "Property", new { id = dto.PropertyId });
    }
}
