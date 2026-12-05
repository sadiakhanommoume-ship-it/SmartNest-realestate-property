using Microsoft.EntityFrameworkCore;
using SmartNest.DataAccess.Data;
using SmartNest.Entities.Dtos;
using SmartNest.Entities.Models;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Services;

public class MasterDataFacade : IMasterDataFacade
{
    private readonly SmartNestDbContext _db;
    public MasterDataFacade(SmartNestDbContext db) => _db = db;

    // ================= Locations =================
    public Task<List<LocationDto>> GetLocationsAsync() =>
        _db.Locations.AsNoTracking().OrderBy(l => l.Name)
            .Select(l => new LocationDto { Id = l.Id, Name = l.Name, City = l.City })
            .ToListAsync();

    public Task<LocationDto?> GetLocationByIdAsync(int id) =>
        _db.Locations.AsNoTracking().Where(l => l.Id == id)
            .Select(l => new LocationDto { Id = l.Id, Name = l.Name, City = l.City })
            .FirstOrDefaultAsync();

    public async Task<ServiceResult<int>> CreateLocationAsync(LocationSaveDto dto)
    {
        var name = dto.Name.Trim();
        if (name.Length == 0 || string.IsNullOrWhiteSpace(dto.City))
            return ServiceResult<int>.Fail("Name and city are required.");
        if (await _db.Locations.AnyAsync(l => l.Name == name))      // rule: names must be unique
            return ServiceResult<int>.Fail("A location with this name already exists.");

        var cityName = dto.City.Trim();
        var cityRow = await _db.Cities.FirstOrDefaultAsync(c => c.Name == cityName);   // link to the Cities table when the city is known
        var loc = new Location { Name = name, City = cityName, CityId = cityRow?.Id };
        _db.Locations.Add(loc);
        await _db.SaveChangesAsync();
        return ServiceResult<int>.Ok(loc.Id, "Location added.");
    }

    public async Task<ServiceResult<bool>> UpdateLocationAsync(int id, LocationSaveDto dto)
    {
        var loc = await _db.Locations.FirstOrDefaultAsync(l => l.Id == id);
        if (loc is null) return ServiceResult<bool>.Fail("Location not found.");

        var name = dto.Name.Trim();
        if (name.Length == 0 || string.IsNullOrWhiteSpace(dto.City))
            return ServiceResult<bool>.Fail("Name and city are required.");
        if (await _db.Locations.AnyAsync(l => l.Name == name && l.Id != id))
            return ServiceResult<bool>.Fail("A location with this name already exists.");

        var cityName = dto.City.Trim();
        var cityRow = await _db.Cities.FirstOrDefaultAsync(c => c.Name == cityName);
        loc.Name = name;
        loc.City = cityName;
        loc.CityId = cityRow?.Id;
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true, "Location updated.");
    }

    public async Task<ServiceResult<bool>> DeleteLocationAsync(int id)
    {
        var loc = await _db.Locations.FirstOrDefaultAsync(l => l.Id == id);
        if (loc is null) return ServiceResult<bool>.Fail("Location not found.");

        // rule: a location already used by a property cannot be deleted
        // (soft-deleted properties are checked too, because their rows still exist)
        if (await _db.Properties.AnyAsync(p => p.LocationId == id))
            return ServiceResult<bool>.Fail("This location is used by a property, so it cannot be deleted.");

        _db.Locations.Remove(loc);
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true, "Location deleted.");
    }

    // ================= Cities =================
    public Task<List<LookupItemDto>> GetDivisionsAsync() =>
        _db.Divisions.AsNoTracking().OrderBy(d => d.Name)
            .Select(d => new LookupItemDto { Id = d.Id, Name = d.Name })
            .ToListAsync();

    public Task<List<CityDto>> GetCitiesAsync() =>
        _db.Cities.AsNoTracking().OrderBy(c => c.Name)
            .Select(c => new CityDto
            {
                Id = c.Id,
                Name = c.Name,
                DivisionId = c.DivisionId,
                DivisionName = c.Division.Name,
                AreaCount = c.Locations.Count()
            })
            .ToListAsync();

    public Task<CityDto?> GetCityByIdAsync(int id) =>
        _db.Cities.AsNoTracking().Where(c => c.Id == id)
            .Select(c => new CityDto
            {
                Id = c.Id,
                Name = c.Name,
                DivisionId = c.DivisionId,
                DivisionName = c.Division.Name,
                AreaCount = c.Locations.Count()
            })
            .FirstOrDefaultAsync();

    public async Task<ServiceResult<int>> CreateCityAsync(CitySaveDto dto)
    {
        var name = dto.Name.Trim();
        if (name.Length == 0) return ServiceResult<int>.Fail("Name is required.");
        if (!await _db.Divisions.AnyAsync(d => d.Id == dto.DivisionId)) return ServiceResult<int>.Fail("Selected division does not exist.");
        if (await _db.Cities.AnyAsync(c => c.Name == name && c.DivisionId == dto.DivisionId))
            return ServiceResult<int>.Fail("This city already exists in the selected division.");

        var city = new City { Name = name, DivisionId = dto.DivisionId };
        _db.Cities.Add(city);
        await _db.SaveChangesAsync();
        return ServiceResult<int>.Ok(city.Id, "City added.");
    }

    public async Task<ServiceResult<bool>> UpdateCityAsync(int id, CitySaveDto dto)
    {
        var city = await _db.Cities.FirstOrDefaultAsync(c => c.Id == id);
        if (city is null) return ServiceResult<bool>.Fail("City not found.");

        var name = dto.Name.Trim();
        if (name.Length == 0) return ServiceResult<bool>.Fail("Name is required.");
        if (!await _db.Divisions.AnyAsync(d => d.Id == dto.DivisionId)) return ServiceResult<bool>.Fail("Selected division does not exist.");
        if (await _db.Cities.AnyAsync(c => c.Name == name && c.DivisionId == dto.DivisionId && c.Id != id))
            return ServiceResult<bool>.Fail("This city already exists in the selected division.");

        var oldName = city.Name;
        city.Name = name;
        city.DivisionId = dto.DivisionId;

        // keep the text column of its areas in step with the new city name
        if (oldName != name)
        {
            var areas = await _db.Locations.Where(l => l.CityId == id).ToListAsync();
            foreach (var a in areas) a.City = name;
        }

        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true, "City updated.");
    }

    public async Task<ServiceResult<bool>> DeleteCityAsync(int id)
    {
        var city = await _db.Cities.FirstOrDefaultAsync(c => c.Id == id);
        if (city is null) return ServiceResult<bool>.Fail("City not found.");

        // rule: a value that is already used cannot be deleted
        if (await _db.Locations.AnyAsync(l => l.CityId == id || l.City == city.Name))
            return ServiceResult<bool>.Fail("This city has areas (locations), so it cannot be deleted.");

        _db.Cities.Remove(city);
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true, "City deleted.");
    }
    // ================= Amenities =================
    public Task<List<AmenityDto>> GetAmenitiesAsync() =>
        _db.Amenities.AsNoTracking().OrderBy(a => a.Name)
            .Select(a => new AmenityDto
            {
                Id = a.Id,
                Name = a.Name,
                IsActive = a.IsActive,
                UsedCount = a.PropertyAmenities.Count()
            })
            .ToListAsync();

    public Task<AmenityDto?> GetAmenityByIdAsync(int id) =>
        _db.Amenities.AsNoTracking().Where(a => a.Id == id)
            .Select(a => new AmenityDto
            {
                Id = a.Id,
                Name = a.Name,
                IsActive = a.IsActive,
                UsedCount = a.PropertyAmenities.Count()
            })
            .FirstOrDefaultAsync();

    public async Task<ServiceResult<int>> CreateAmenityAsync(AmenitySaveDto dto)
    {
        var name = dto.Name.Trim();
        if (name.Length == 0) return ServiceResult<int>.Fail("Name is required.");
        if (await _db.Amenities.AnyAsync(a => a.Name == name))
            return ServiceResult<int>.Fail("An amenity with this name already exists.");

        var amenity = new Amenity { Name = name, IsActive = dto.IsActive };
        _db.Amenities.Add(amenity);
        await _db.SaveChangesAsync();
        return ServiceResult<int>.Ok(amenity.Id, "Amenity added.");
    }

    public async Task<ServiceResult<bool>> UpdateAmenityAsync(int id, AmenitySaveDto dto)
    {
        var amenity = await _db.Amenities.FirstOrDefaultAsync(a => a.Id == id);
        if (amenity is null) return ServiceResult<bool>.Fail("Amenity not found.");

        var name = dto.Name.Trim();
        if (name.Length == 0) return ServiceResult<bool>.Fail("Name is required.");
        if (await _db.Amenities.AnyAsync(a => a.Name == name && a.Id != id))
            return ServiceResult<bool>.Fail("An amenity with this name already exists.");

        amenity.Name = name;
        amenity.IsActive = dto.IsActive;
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true, "Amenity updated.");
    }

    public async Task<ServiceResult<bool>> DeleteAmenityAsync(int id)
    {
        var amenity = await _db.Amenities.FirstOrDefaultAsync(a => a.Id == id);
        if (amenity is null) return ServiceResult<bool>.Fail("Amenity not found.");

        // a value already used by a property cannot be deleted (untick "Active" instead)
        var used = await _db.PropertyAmenities.CountAsync(x => x.AmenityId == id);
        if (used > 0)
            return ServiceResult<bool>.Fail($"This amenity is used by {used} propert{(used == 1 ? "y" : "ies")}. Edit it and untick Active instead of deleting.");

        _db.Amenities.Remove(amenity);
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true, "Amenity deleted.");
    }

    // ================= Property types =================
    public Task<List<LookupItemDto>> GetPropertyTypesAsync() =>
        _db.PropertyTypes.AsNoTracking().OrderBy(t => t.Name)
            .Select(t => new LookupItemDto { Id = t.Id, Name = t.Name })
            .ToListAsync();

    public Task<LookupItemDto?> GetPropertyTypeByIdAsync(int id) =>
        _db.PropertyTypes.AsNoTracking().Where(t => t.Id == id)
            .Select(t => new LookupItemDto { Id = t.Id, Name = t.Name })
            .FirstOrDefaultAsync();

    public async Task<ServiceResult<int>> CreatePropertyTypeAsync(PropertyTypeSaveDto dto)
    {
        var name = dto.Name.Trim();
        if (name.Length == 0) return ServiceResult<int>.Fail("Name is required.");
        if (await _db.PropertyTypes.AnyAsync(t => t.Name == name))
            return ServiceResult<int>.Fail("A property type with this name already exists.");

        var type = new PropertyType { Name = name };
        _db.PropertyTypes.Add(type);
        await _db.SaveChangesAsync();
        return ServiceResult<int>.Ok(type.Id, "Property type added.");
    }

    public async Task<ServiceResult<bool>> UpdatePropertyTypeAsync(int id, PropertyTypeSaveDto dto)
    {
        var type = await _db.PropertyTypes.FirstOrDefaultAsync(t => t.Id == id);
        if (type is null) return ServiceResult<bool>.Fail("Property type not found.");

        var name = dto.Name.Trim();
        if (name.Length == 0) return ServiceResult<bool>.Fail("Name is required.");
        if (await _db.PropertyTypes.AnyAsync(t => t.Name == name && t.Id != id))
            return ServiceResult<bool>.Fail("A property type with this name already exists.");

        type.Name = name;
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true, "Property type updated.");
    }

    public async Task<ServiceResult<bool>> DeletePropertyTypeAsync(int id)
    {
        var type = await _db.PropertyTypes.FirstOrDefaultAsync(t => t.Id == id);
        if (type is null) return ServiceResult<bool>.Fail("Property type not found.");

        if (await _db.Properties.AnyAsync(p => p.PropertyTypeId == id))
            return ServiceResult<bool>.Fail("This property type is used by a property, so it cannot be deleted.");

        _db.PropertyTypes.Remove(type);
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true, "Property type deleted.");
    }
}
