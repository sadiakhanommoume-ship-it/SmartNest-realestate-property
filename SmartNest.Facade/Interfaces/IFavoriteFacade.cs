using SmartNest.Entities.Dtos;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Interfaces;

public interface IFavoriteFacade
{
    Task<ServiceResult<bool>> AddAsync(string userId, int propertyId);
    Task<ServiceResult<bool>> RemoveAsync(string userId, int propertyId);
    Task<List<FavoriteItemDto>> GetMineAsync(string userId);
}
