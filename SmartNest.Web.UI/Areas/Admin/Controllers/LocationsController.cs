using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmartNest.Entities.Dtos;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Areas.Admin.Controllers;

// "Areas" in the menu = Locations (Mirpur 10, Uttara 6 ...)
[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class LocationsController : Controller
{
    private readonly IMasterDataFacade _master;
    public LocationsController(IMasterDataFacade master) => _master = master;

    // City dropdown: the cities Admin created in "Cities" (the area's current city is kept even if it is not in the list)
    private async Task LoadCitiesAsync(string? current = null)
    {
        var names = (await _master.GetCitiesAsync()).Select(c => c.Name).Distinct().ToList();
        if (!string.IsNullOrWhiteSpace(current) && !names.Contains(current)) names.Add(current);
        ViewBag.Cities = new SelectList(names.OrderBy(n => n));
    }

    // Get All
    public async Task<IActionResult> Index() => View(await _master.GetLocationsAsync());

    // Insert
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadCitiesAsync();
        return View(new LocationSaveDto());
    }

    [HttpPost]
    public async Task<IActionResult> Create(LocationSaveDto dto)
    {
        await LoadCitiesAsync(dto.City);
        if (!ModelState.IsValid) return View(dto);
        var r = await _master.CreateLocationAsync(dto);
        if (!r.Success)
        {
            ModelState.AddModelError(string.Empty, r.Message);
            return View(dto);
        }
        TempData["Success"] = r.Message;
        return RedirectToAction(nameof(Index));
    }

    // Get By Id -> Update
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var loc = await _master.GetLocationByIdAsync(id);
        if (loc is null) return NotFound();
        await LoadCitiesAsync(loc.City);
        ViewBag.Id = id;
        return View(new LocationSaveDto { Name = loc.Name, City = loc.City });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, LocationSaveDto dto)
    {
        ViewBag.Id = id;
        await LoadCitiesAsync(dto.City);
        if (!ModelState.IsValid) return View(dto);
        var r = await _master.UpdateLocationAsync(id, dto);
        if (!r.Success)
        {
            ModelState.AddModelError(string.Empty, r.Message);
            return View(dto);
        }
        TempData["Success"] = r.Message;
        return RedirectToAction(nameof(Index));
    }

    // Delete
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await _master.DeleteLocationAsync(id);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return RedirectToAction(nameof(Index));
    }
}
