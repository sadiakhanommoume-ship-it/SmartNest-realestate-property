using SmartNest.Entities.Dtos;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Interfaces;

public interface IPropertyFacade
{
    Task<ServiceResult<PagedResult<PropertyListItemDto>>> SearchApprovedAsync(PropertySearchDto filter);
}
