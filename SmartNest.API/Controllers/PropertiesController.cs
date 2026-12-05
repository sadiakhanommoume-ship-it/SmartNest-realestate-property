using Microsoft.AspNetCore.Mvc;
using SmartNest.Entities.Dtos;
using SmartNest.Facade.Interfaces;

namespace SmartNest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyFacade _properties;
    public PropertiesController(IPropertyFacade properties) => _properties = properties;

    // Public: Guest can browse approved properties (10 per page)
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] PropertySearchDto filter)
    {
        var result = await _properties.SearchApprovedAsync(filter);
        return result.Success ? Ok(result.Data) : BadRequest(new { message = result.Message });
    }
}
