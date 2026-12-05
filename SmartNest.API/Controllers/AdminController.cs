using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.Entities.Dtos;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.API.Controllers;

// Only the Admin can use this controller
[ApiController]
[Route("api/admin")]
[Authorize(Roles = Roles.Admin)]
public class AdminController : ControllerBase
{
    private readonly IAdminFacade _admin;
    public AdminController(IAdminFacade admin) => _admin = admin;

    private string AdminId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard() => Ok((await _admin.GetDashboardAsync()).Data);

    [HttpGet("properties/pending")]
    public async Task<IActionResult> Pending() => Ok((await _admin.GetPendingPropertiesAsync()).Data);

    [HttpPost("properties/{id:int}/approve")]
    public async Task<IActionResult> Approve(int id)
    {
        var r = await _admin.ApproveAsync(id, AdminId);
        return r.Success ? Ok(new { message = r.Message }) : BadRequest(new { message = r.Message });
    }

    [HttpPost("properties/{id:int}/reject")]
    public async Task<IActionResult> Reject(int id, [FromBody] RejectDto dto)
    {
        var r = await _admin.RejectAsync(id, dto.Reason, AdminId);
        return r.Success ? Ok(new { message = r.Message }) : BadRequest(new { message = r.Message });
    }

    [HttpDelete("properties/{id:int}")]
    public async Task<IActionResult> DeleteProperty(int id)
    {
        var r = await _admin.DeletePropertyAsync(id, AdminId);
        return r.Success ? Ok(new { message = r.Message }) : NotFound(new { message = r.Message });
    }

    // GET api/admin/users            -> everyone
    // GET api/admin/users?role=Agent -> only agents
    [HttpGet("users")]
    public async Task<IActionResult> Users([FromQuery] string? role) => Ok((await _admin.GetUsersAsync(role)).Data);

    [HttpPost("users/{id}/block")]
    public async Task<IActionResult> Block(string id)
    {
        var r = await _admin.SetBlockedAsync(id, AdminId, true);
        return r.Success ? Ok(new { message = r.Message }) : BadRequest(new { message = r.Message });
    }

    [HttpPost("users/{id}/unblock")]
    public async Task<IActionResult> Unblock(string id)
    {
        var r = await _admin.SetBlockedAsync(id, AdminId, false);
        return r.Success ? Ok(new { message = r.Message }) : BadRequest(new { message = r.Message });
    }
}
