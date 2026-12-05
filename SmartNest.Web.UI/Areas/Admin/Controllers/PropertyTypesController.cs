using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Entities.Dtos;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.Web.UI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class PropertyTypesController : Controller
{
    private readonly IMasterDataFacade _master;
    public PropertyTypesController(IMasterDataFacade master) => _master = master;

    // Get All
    public async Task<IActionResult> Index() => View(await _master.GetPropertyTypesAsync());

    // Insert
    [HttpGet]
    public IActionResult Create() => View(new PropertyTypeSaveDto());

    [HttpPost]
    public async Task<IActionResult> Create(PropertyTypeSaveDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        var r = await _master.CreatePropertyTypeAsync(dto);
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
        var type = await _master.GetPropertyTypeByIdAsync(id);
        if (type is null) return NotFound();
        ViewBag.Id = id;
        return View(new PropertyTypeSaveDto { Name = type.Name });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, PropertyTypeSaveDto dto)
    {
        ViewBag.Id = id;
        if (!ModelState.IsValid) return View(dto);
        var r = await _master.UpdatePropertyTypeAsync(id, dto);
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
        var r = await _master.DeletePropertyTypeAsync(id);
        TempData[r.Success ? "Success" : "Error"] = r.Message;
        return RedirectToAction(nameof(Index));
    }
}
