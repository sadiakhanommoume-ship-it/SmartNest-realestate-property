using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmartNest.Entities.Dtos;
using SmartNest.Facade.Interfaces;

namespace SmartNest.Web.UI.Controllers;

public class HomeController : Controller
{
    private readonly IPropertyFacade _properties;
    private readonly ILookupFacade _lookups;

    public HomeController(IPropertyFacade properties, ILookupFacade lookups)
    {
        _properties = properties;
        _lookups = lookups;
    }

    // Home page = property list with filters (location, type, listing type, price, bedrooms) and paging
    public async Task<IActionResult> Index(PropertySearchDto filter)
    {
        ViewBag.Locations = new SelectList(await _lookups.GetLocationsAsync(), "Id", "Name", filter.LocationId);
        ViewBag.Types = new SelectList(await _lookups.GetPropertyTypesAsync(), "Id", "Name", filter.PropertyTypeId);
        ViewBag.Filter = filter;

        var result = await _properties.SearchApprovedAsync(filter);
        if (!result.Success)
        {
            ViewBag.Error = result.Message;
            return View(new PagedResult<PropertyListItemDto>());
        }
        return View(result.Data);
    }

    public IActionResult Error() => Content("Something went wrong.");
}
