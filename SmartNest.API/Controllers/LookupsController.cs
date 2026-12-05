using Microsoft.AspNetCore.Mvc;
using SmartNest.Facade.Interfaces;

namespace SmartNest.API.Controllers;

// Public lists used by dropdowns (Add property form, search filters)
[ApiController]
[Route("api/lookups")]
public class LookupsController : ControllerBase
{
    private readonly ILookupFacade _lookups;
    public LookupsController(ILookupFacade lookups) => _lookups = lookups;

    [HttpGet("locations")]
    public async Task<IActionResult> Locations() => Ok(await _lookups.GetLocationsAsync());

    [HttpGet("property-types")]
    public async Task<IActionResult> PropertyTypes() => Ok(await _lookups.GetPropertyTypesAsync());
}
