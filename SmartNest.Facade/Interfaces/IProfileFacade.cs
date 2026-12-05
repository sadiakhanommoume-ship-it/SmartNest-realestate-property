using SmartNest.Entities.Dtos;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Interfaces;

// "My Profile" and "Change Password" - the same for Admin, Agent and User
public interface IProfileFacade
{
    Task<ServiceResult<ProfileDto>> GetProfileAsync(string userId);
    Task<ServiceResult<bool>> UpdateProfileAsync(string userId, UpdateProfileDto dto);
    Task<ServiceResult<bool>> ChangePasswordAsync(string userId, ChangePasswordDto dto);
}
