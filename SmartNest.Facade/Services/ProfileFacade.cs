using Microsoft.AspNetCore.Identity;
using SmartNest.Entities.Dtos;
using SmartNest.Entities.Models;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Services;

public class ProfileFacade : IProfileFacade
{
    private readonly UserManager<ApplicationUser> _users;
    public ProfileFacade(UserManager<ApplicationUser> users) => _users = users;

    public async Task<ServiceResult<ProfileDto>> GetProfileAsync(string userId)
    {
        var user = await _users.FindByIdAsync(userId);
        if (user is null) return ServiceResult<ProfileDto>.Fail("Account not found.");

        var roles = await _users.GetRolesAsync(user);
        return ServiceResult<ProfileDto>.Ok(new ProfileDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? "",
            Phone = user.PhoneNumber,
            Role = roles.FirstOrDefault() ?? Roles.User,
            CreatedAt = user.CreatedAt
        });
    }

    public async Task<ServiceResult<bool>> UpdateProfileAsync(string userId, UpdateProfileDto dto)
    {
        var user = await _users.FindByIdAsync(userId);
        if (user is null) return ServiceResult<bool>.Fail("Account not found.");

        var name = dto.FullName.Trim();
        if (name.Length == 0) return ServiceResult<bool>.Fail("Name is required.");

        user.FullName = name;
        user.PhoneNumber = dto.Phone.Trim();
        var result = await _users.UpdateAsync(user);
        return result.Succeeded
            ? ServiceResult<bool>.Ok(true, "Profile updated.")
            : ServiceResult<bool>.Fail(string.Join(" ", result.Errors.Select(e => e.Description)));
    }

    public async Task<ServiceResult<bool>> ChangePasswordAsync(string userId, ChangePasswordDto dto)
    {
        var user = await _users.FindByIdAsync(userId);
        if (user is null) return ServiceResult<bool>.Fail("Account not found.");

        // Identity checks the current password and the password rules (8+ chars, capital, small, number)
        var result = await _users.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        return result.Succeeded
            ? ServiceResult<bool>.Ok(true, "Password changed.")
            : ServiceResult<bool>.Fail(string.Join(" ", result.Errors.Select(e => e.Description)));
    }
}
