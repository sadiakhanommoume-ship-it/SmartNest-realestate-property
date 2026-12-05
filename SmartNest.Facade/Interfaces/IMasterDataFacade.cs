using SmartNest.Entities.Dtos;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Interfaces;

// Admin manages the Locations and Property types that Agents choose from
public interface IMasterDataFacade
{
    Task<List<LocationDto>> GetLocationsAsync();
    Task<LocationDto?> GetLocationByIdAsync(int id);
    Task<ServiceResult<int>> CreateLocationAsync(LocationSaveDto dto);
    Task<ServiceResult<bool>> UpdateLocationAsync(int id, LocationSaveDto dto);
    Task<ServiceResult<bool>> DeleteLocationAsync(int id);

    // Cities (Division -> City -> Location)
    Task<List<LookupItemDto>> GetDivisionsAsync();
    Task<List<CityDto>> GetCitiesAsync();
    Task<CityDto?> GetCityByIdAsync(int id);
    Task<ServiceResult<int>> CreateCityAsync(CitySaveDto dto);
    Task<ServiceResult<bool>> UpdateCityAsync(int id, CitySaveDto dto);
    Task<ServiceResult<bool>> DeleteCityAsync(int id);

    // Amenities (Lift, Parking ...)
    Task<List<AmenityDto>> GetAmenitiesAsync();
    Task<AmenityDto?> GetAmenityByIdAsync(int id);
    Task<ServiceResult<int>> CreateAmenityAsync(AmenitySaveDto dto);
    Task<ServiceResult<bool>> UpdateAmenityAsync(int id, AmenitySaveDto dto);
    Task<ServiceResult<bool>> DeleteAmenityAsync(int id);

    Task<List<LookupItemDto>> GetPropertyTypesAsync();
    Task<LookupItemDto?> GetPropertyTypeByIdAsync(int id);
    Task<ServiceResult<int>> CreatePropertyTypeAsync(PropertyTypeSaveDto dto);
    Task<ServiceResult<bool>> UpdatePropertyTypeAsync(int id, PropertyTypeSaveDto dto);
    Task<ServiceResult<bool>> DeletePropertyTypeAsync(int id);
}