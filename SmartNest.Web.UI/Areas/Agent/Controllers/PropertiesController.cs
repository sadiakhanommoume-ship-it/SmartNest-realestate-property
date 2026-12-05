using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmartNest.Entities.Dtos;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Areas.Agent.Controllers;

[Area("Agent")]
[Authorize(Roles = Roles.Agent)]
public class PropertiesController : Controller
{
    private readonly IAgentFacade _agent;
    private readonly ILookupFacade _lookups;

    public PropertiesController(IAgentFacade agent, ILookupFacade lookups)
    {
        _agent = agent;
        _lookups = lookups;
    }

    // The agent's id comes from the login cookie, never from the form
    private string AgentId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Fills the Location and Property type dropdowns (lists made by the Admin)
    private async Task LoadLookupsAsync()
    {
        ViewBag.Locations = new SelectList(await _lookups.GetLocationsAsync(), "Id", "Name");
        ViewBag.Types = new SelectList(await _lookups.GetPropertyTypesAsync(), "Id", "Name");
        ViewBag.Amenities = await _lookups.GetAmenitiesAsync();
        ViewBag.FeeInfo = (await _agent.GetListingFeeInfoAsync(AgentId)).Data;   // "first property is free" banner
    }

    private static List<ImageFileDto> ToDtos(List<IFormFile> files) =>
        files.Where(f => f.Length > 0)
             .Select(f => new ImageFileDto { FileName = f.FileName, Length = f.Length, Content = f.OpenReadStream() })
             .ToList();

    // ---------------- Insert ----------------
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync();
        return View(new PropertyCreateDto());
    }

    [HttpPost]
    public async Task<IActionResult> Create(PropertyCreateDto dto, List<IFormFile> images)
    {
        await LoadLookupsAsync();
        if (!ModelState.IsValid) return View(dto);

        var result = await _agent.CreatePropertyAsync(AgentId, dto, ToDtos(images));
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(dto);
        }

        TempData["Success"] = result.Message;

        // Not the first property: the agent must pay the listing fee before the Admin can see it
        if (result.Data!.PaymentRequired)
            return RedirectToAction("Pay", "Payments", new { area = "Agent", id = result.Data.PaymentId });

        return RedirectToAction("Index", "Dashboard");
    }

    // ---------------- Get By Id -> Update ----------------
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _agent.GetMyPropertyAsync(AgentId, id);
        if (!result.Success) return NotFound();
        await LoadLookupsAsync();
        return View(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, PropertyCreateDto dto)
    {
        var current = await _agent.GetMyPropertyAsync(AgentId, id);
        if (!current.Success) return NotFound();
        await LoadLookupsAsync();

        if (!ModelState.IsValid)
        {
            Apply(current.Data!, dto);
            return View(current.Data);
        }

        var result = await _agent.UpdatePropertyAsync(AgentId, id, dto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            Apply(current.Data!, dto);
            return View(current.Data);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction("Index", "Dashboard");
    }

    // ---------------- Images ----------------
    [HttpPost]
    public async Task<IActionResult> AddImages(int id, List<IFormFile> images)
    {
        var result = await _agent.AddImagesAsync(AgentId, id, ToDtos(images));
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Edit), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteImage(int id, int imageId)
    {
        var result = await _agent.DeleteImageAsync(AgentId, id, imageId);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Edit), new { id });
    }

    // ---------------- Delete (soft) ----------------
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _agent.DeletePropertyAsync(AgentId, id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction("Index", "Dashboard");
    }

    // keeps what the agent typed when the page is shown again with an error
    private static void Apply(AgentPropertyEditDto target, PropertyCreateDto src)
    {
        target.Title = src.Title;
        target.Description = src.Description;
        target.Price = src.Price;
        target.Bedrooms = src.Bedrooms;
        target.Bathrooms = src.Bathrooms;
        target.AreaSqft = src.AreaSqft;
        target.ListingType = src.ListingType;
        target.LocationId = src.LocationId;
        target.PropertyTypeId = src.PropertyTypeId;
        target.AmenityIds = src.AmenityIds;
    }
}
