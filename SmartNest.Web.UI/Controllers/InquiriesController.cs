using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Entities.Dtos;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Controllers;

[Authorize(Roles = Roles.User)]
public class InquiriesController : Controller
{
    private readonly IInquiryFacade _inquiries;
    public InquiriesController(IInquiryFacade inquiries) => _inquiries = inquiries;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // the User's own inquiry history (with the agents' replies)
    public async Task<IActionResult> Index() => View(await _inquiries.GetMineAsync(UserId));

    [HttpPost]
    public async Task<IActionResult> Send(SendInquiryDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Please check your message.";
            return RedirectToAction("Details", "Property", new { id = dto.PropertyId });
        }

        var r = await _inquiries.SendAsync(UserId, dto);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return RedirectToAction("Details", "Property", new { id = dto.PropertyId });
    }
}
