using SmartNest.Entities.Dtos;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Interfaces;

public interface IAdminFacade
{
    Task<ServiceResult<AdminDashboardDto>> GetDashboardAsync();
    Task<ServiceResult<List<PendingPropertyDto>>> GetPendingPropertiesAsync();
    Task<ServiceResult<List<AdminPropertyListItemDto>>> GetAllPropertiesAsync(SmartNest.Entities.Enums.PropertyStatus? status);   // Get All
    Task<ServiceResult<AdminPropertyDetailDto>> GetPropertyByIdAsync(int propertyId);                                              // Get By Id
    Task<ServiceResult<bool>> ApproveAsync(int propertyId, string adminId);
    Task<ServiceResult<bool>> RejectAsync(int propertyId, string reason, string? adminId = null);
    Task<ServiceResult<bool>> DeletePropertyAsync(int propertyId, string? adminId = null);
    Task<ServiceResult<List<AdminUserDto>>> GetUsersAsync(string? role, bool blockedOnly = false);
    Task<ServiceResult<List<AdminPropertyListItemDto>>> GetDeletedPropertiesAsync();   // soft-deleted properties
    Task<ServiceResult<bool>> SetBlockedAsync(string userId, string adminId, bool blocked);
}
