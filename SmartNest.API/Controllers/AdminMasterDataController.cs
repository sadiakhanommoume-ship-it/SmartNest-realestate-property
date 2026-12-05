using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Entities.Dtos;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.API.Controllers;

// Admin adds / edits / deletes Locations and Property types
[ApiController]
[Route("api/admin")]
[Authorize(Roles = Roles.Admin)]
public class AdminMasterDataController : ControllerBase
{
    private readonly IMasterDataFacade _master;
    public AdminMasterDataController(IMasterDataFacade master) => _master = master;

    // ---------- Locations ----------
    [HttpGet("locations")]
    public async Task<IActionResult> GetLocations() => Ok(await _master.GetLocationsAsync());

    [HttpPost("locations")]
    public async Task<IActionResult> CreateLocation([FromBody] LocationSaveDto dto)
    {
        var r = await _master.CreateLocationAsync(dto);
        return r.Success ? Ok(new { id = r.Data, message = r.Message }) : BadRequest(new { message = r.Message });
    }

    [HttpPut("locations/{id:int}")]
    public async Task<IActionResult> UpdateLocation(int id, [FromBody] LocationSaveDto dto)
    {
        var r = await _master.UpdateLocationAsync(id, dto);
        return r.Success ? Ok(new { message = r.Message }) : BadRequest(new { message = r.Message });
    }

    [HttpDelete("locations/{id:int}")]
    public async Task<IActionResult> DeleteLocation(int id)
    {
        var r = await _master.DeleteLocationAsync(id);
        return r.Success ? Ok(new { message = r.Message }) : BadRequest(new { message = r.Message });
    }

    // ---------- Property types ----------
    [HttpGet("property-types")]
    public async Task<IActionResult> GetPropertyTypes() => Ok(await _master.GetPropertyTypesAsync());

    [HttpPost("property-types")]
    public async Task<IActionResult> CreatePropertyType([FromBody] PropertyTypeSaveDto dto)
    {
        var r = await _master.CreatePropertyTypeAsync(dto);
        return r.Success ? Ok(new { id = r.Data, message = r.Message }) : BadRequest(new { message = r.Message });
    }

    [HttpPut("property-types/{id:int}")]
    public async Task<IActionResult> UpdatePropertyType(int id, [FromBody] PropertyTypeSaveDto dto)
    {
        var r = await _master.UpdatePropertyTypeAsync(id, dto);
        return r.Success ? Ok(new { message = r.Message }) : BadRequest(new { message = r.Message });
    }

    [HttpDelete("property-types/{id:int}")]
    public async Task<IActionResult> DeletePropertyType(int id)
    {
        var r = await _master.DeletePropertyTypeAsync(id);
        return r.Success ? Ok(new { message = r.Message }) : BadRequest(new { message = r.Message });
    }
}
