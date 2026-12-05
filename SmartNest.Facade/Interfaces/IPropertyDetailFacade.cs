using SmartNest.Entities.Dtos;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Interfaces;

public interface IPropertyDetailFacade
{
    // userId = null for a Guest. isUser = true when the viewer has the "User" role.
    Task<ServiceResult<PropertyDetailDto>> GetDetailAsync(int propertyId, string? userId, bool isUser);
    // the properties a User opened (latest first, each property once)
    Task<List<ViewHistoryItemDto>> GetViewHistoryAsync(string userId, int take = 50);
}
