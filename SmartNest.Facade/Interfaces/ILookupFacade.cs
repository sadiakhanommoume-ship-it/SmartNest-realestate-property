using SmartNest.Entities.Dtos;

namespace SmartNest.Facade.Interfaces;

public interface ILookupFacade
{
    Task<List<LookupItemDto>> GetLocationsAsync();
    Task<List<LookupItemDto>> GetPropertyTypesAsync();
    Task<List<LookupItemDto>> GetAmenitiesAsync();   // active amenities, for the Add / Edit property form
}