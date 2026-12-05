using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmartNest.Entities.Dtos;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class CitiesController : Controller
{
    private readonly IMasterDataFacade _master;
    public CitiesController(IMasterDataFacade master) => _master = master;

    private async Task LoadDivisionsAsync() =>
        ViewBag.Divisions = new SelectList(await _master.GetDivisionsAsync(), "Id", "Name");

    // Get All
    public async Task<IActionResult> Index() => View(await _master.GetCitiesAsync());

    // Insert
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadDivisionsAsync();
        return View(new CitySaveDto());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CitySaveDto dto)
    {
        await LoadDivisionsAsync();
        if (!ModelState.IsValid) return View(dto);
        var r = await _master.CreateCityAsync(dto);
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
        var city = await _master.GetCityByIdAsync(id);
        if (city is null) return NotFound();
        await LoadDivisionsAsync();
        ViewBag.Id = id;
        return View(new CitySaveDto { Name = city.Name, DivisionId = city.DivisionId });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, CitySaveDto dto)
    {
        ViewBag.Id = id;
        await LoadDivisionsAsync();
        if (!ModelState.IsValid) return View(dto);
        var r = await _master.UpdateCityAsync(id, dto);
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
        var r = await _master.DeleteCityAsync(id);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return RedirectToAction(nameof(Index));
    }
}
