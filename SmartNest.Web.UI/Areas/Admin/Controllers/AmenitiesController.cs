using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Entities.Dtos;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class AmenitiesController : Controller
{
    private readonly IMasterDataFacade _master;
    public AmenitiesController(IMasterDataFacade master) => _master = master;

    // Get All
    public async Task<IActionResult> Index() => View(await _master.GetAmenitiesAsync());

    // Insert
    [HttpGet]
    public IActionResult Create() => View(new AmenitySaveDto());

    [HttpPost]
    public async Task<IActionResult> Create(AmenitySaveDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        var r = await _master.CreateAmenityAsync(dto);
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
        var a = await _master.GetAmenityByIdAsync(id);
        if (a is null) return NotFound();
        ViewBag.Id = id;
        return View(new AmenitySaveDto { Name = a.Name, IsActive = a.IsActive });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, AmenitySaveDto dto)
    {
        ViewBag.Id = id;
        if (!ModelState.IsValid) return View(dto);
        var r = await _master.UpdateAmenityAsync(id, dto);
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
        var r = await _master.DeleteAmenityAsync(id);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return RedirectToAction(nameof(Index));
    }
}