using Microsoft.EntityFrameworkCore;
using SmartNest.DataAccess.Data;
using SmartNest.Entities.Dtos;
using SmartNest.Facade.Interfaces;

namespace SmartNest.Facade.Services;

public class LookupFacade : ILookupFacade
{
    private readonly SmartNestDbContext _db;
    public LookupFacade(SmartNestDbContext db) => _db = db;

    public Task<List<LookupItemDto>> GetLocationsAsync() =>
        _db.Locations.AsNoTracking().OrderBy(l => l.Name)
            .Select(l => new LookupItemDto { Id = l.Id, Name = l.Name })
            .ToListAsync();

    public Task<List<LookupItemDto>> GetPropertyTypesAsync() =>
        _db.PropertyTypes.AsNoTracking().OrderBy(t => t.Name)
            .Select(t => new LookupItemDto { Id = t.Id, Name = t.Name })
            .ToListAsync();

    public Task<List<LookupItemDto>> GetAmenitiesAsync() =>
        _db.Amenities.AsNoTracking().Where(a => a.IsActive).OrderBy(a => a.Name)
            .Select(a => new LookupItemDto { Id = a.Id, Name = a.Name })
            .ToListAsync();
}
