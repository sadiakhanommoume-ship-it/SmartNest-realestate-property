using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SmartNest.Entities.Dtos;
using SmartNest.Entities.Models;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;
using SmartNest.Framework.Helpers;
using SmartNest.Framework.Settings;

namespace SmartNest.Facade.Services;

public class AuthFacade : IAuthFacade
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtSettings _jwt;

    public AuthFacade(UserManager<ApplicationUser> userManager, IOptions<JwtSettings> jwt)
    {
        _userManager = userManager;
        _jwt = jwt.Value;
    }

    public async Task<ServiceResult<string>> RegisterAsync(RegisterDto dto)
    {
        // Rule: only User or Agent. Nobody can register as Admin.
        if (dto.Role != Roles.User && dto.Role != Roles.Agent)
            return ServiceResult<string>.Fail("You can register only as User or Agent.");

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            PhoneNumber = dto.Phone,
            FullName = dto.FullName
        };

        var result = await _userManager.CreateAsync(user, dto.Password);   // also checks unique email + password rules
        if (!result.Succeeded)
            return ServiceResult<string>.Fail(string.Join(" ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, dto.Role);
        return ServiceResult<string>.Ok(user.Id, "Account created successfully.");
    }

    public async Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return ServiceResult<AuthResponseDto>.Fail("Invalid email or password.");

        if (user.IsBlocked)   // Rule: a blocked user cannot log in
            return ServiceResult<AuthResponseDto>.Fail("Your account is blocked. Please contact the admin.");

        var roles = await _userManager.GetRolesAsync(user);
        var (token, expires) = CreateToken(user, roles);

        return ServiceResult<AuthResponseDto>.Ok(new AuthResponseDto
        {
            Token = token,
            FullName = user.FullName,
            Email = user.Email!,
            Role = roles.FirstOrDefault() ?? Roles.User,
            ExpiresAt = expires
        });
    }

    // Used by the website: checks email/password/blocked and returns who the user is
    public async Task<ServiceResult<UserSessionDto>> ValidateCredentialsAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return ServiceResult<UserSessionDto>.Fail("Invalid email or password.");

        if (user.IsBlocked)
            return ServiceResult<UserSessionDto>.Fail("Your account is blocked. Please contact the admin.");

        var roles = await _userManager.GetRolesAsync(user);
        return ServiceResult<UserSessionDto>.Ok(new UserSessionDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email!,
            Role = roles.FirstOrDefault() ?? Roles.User
        });
    }

    private (string token, DateTime expires) CreateToken(ApplicationUser user, IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!),
            new(ClaimTypes.Name, user.FullName)
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes);

        var jwt = new JwtSecurityToken(_jwt.Issuer, _jwt.Audience, claims, expires: expires, signingCredentials: creds);
        return (new JwtSecurityTokenHandler().WriteToken(jwt), expires);
    }
}
