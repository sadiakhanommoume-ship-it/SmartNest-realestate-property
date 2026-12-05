using Microsoft.AspNetCore.Mvc;
using SmartNest.Entities.Dtos;
using SmartNest.Facade.Interfaces;

namespace SmartNest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthFacade _auth;
    public AuthController(IAuthFacade auth) => _auth = auth;

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var result = await _auth.RegisterAsync(dto);
        return result.Success ? Ok(new { message = result.Message }) : BadRequest(new { message = result.Message });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var result = await _auth.LoginAsync(dto);
        return result.Success ? Ok(result.Data) : Unauthorized(new { message = result.Message });
    }
}
