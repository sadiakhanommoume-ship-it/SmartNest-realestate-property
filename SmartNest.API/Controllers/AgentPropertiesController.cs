using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNest.API.Models;
using SmartNest.Entities.Dtos;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;

namespace SmartNest.API.Controllers;

// Only logged-in Agents can use this controller
[ApiController]
[Route("api/agent/properties")]
[Authorize(Roles = Roles.Agent)]
public class AgentPropertiesController : ControllerBase
{
    private readonly IAgentFacade _agent;
    public AgentPropertiesController(IAgentFacade agent) => _agent = agent;

    // The agent's id comes from the JWT token, never from the request body
    private string AgentId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> GetMine()
    {
        var result = await _agent.GetMyPropertiesAsync(AgentId);
        return Ok(result.Data);
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var result = await _agent.GetDashboardAsync(AgentId);
        return Ok(result.Data);
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create([FromForm] PropertyCreateForm form)
    {
        var images = form.Images.Select(f => new ImageFileDto
        {
            FileName = f.FileName,
            Length = f.Length,
            Content = f.OpenReadStream()
        }).ToList();

        var result = await _agent.CreatePropertyAsync(AgentId, form, images);
        return result.Success
            ? Ok(new
            {
                id = result.Data!.PropertyId,
                paymentRequired = result.Data.PaymentRequired,
                paymentId = result.Data.PaymentId,
                fee = result.Data.Fee,
                message = result.Message
            })
            : BadRequest(new { message = result.Message });
    }

    // Pays the listing fee of a property (demo payment)
    [HttpPost("payments/{paymentId:int}/pay")]
    public async Task<IActionResult> Pay(int paymentId)
    {
        var result = await _agent.PayAsync(AgentId, paymentId);
        return result.Success ? Ok(new { message = result.Message }) : BadRequest(new { message = result.Message });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] PropertyCreateDto dto)
    {
        var result = await _agent.UpdatePropertyAsync(AgentId, id, dto);
        return result.Success ? Ok(new { message = result.Message }) : BadRequest(new { message = result.Message });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _agent.DeletePropertyAsync(AgentId, id);
        return result.Success ? Ok(new { message = result.Message }) : NotFound(new { message = result.Message });
    }
}
