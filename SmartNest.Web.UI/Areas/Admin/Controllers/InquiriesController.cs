using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Areas.Admin.Controllers;

// The Admin can look at every inquiry (read only). Only Agents reply.
[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class InquiriesController : Controller
{
    private readonly IInquiryFacade _inquiries;
    public InquiriesController(IInquiryFacade inquiries) => _inquiries = inquiries;

    public async Task<IActionResult> Index() => View(await _inquiries.GetAllAsync());
}
