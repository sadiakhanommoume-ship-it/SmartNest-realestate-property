using Microsoft.EntityFrameworkCore;
using SmartNest.DataAccess.Data;
using SmartNest.Entities.Dtos;
using SmartNest.Entities.Enums;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Services;

public class PropertyFacade : IPropertyFacade
{
    private readonly SmartNestDbContext _db;
    public PropertyFacade(SmartNestDbContext db) => _db = db;

    // Guest / User: browse only Approved, not-deleted properties of non-blocked agents
    public async Task<ServiceResult<PagedResult<PropertyListItemDto>>> SearchApprovedAsync(PropertySearchDto f)
    {
        if (f.MinPrice.HasValue && f.MaxPrice.HasValue && f.MinPrice > f.MaxPrice)
            return ServiceResult<PagedResult<PropertyListItemDto>>.Fail("Minimum price cannot be more than maximum price.");

        var page = f.Page < 1 ? 1 : f.Page;

        var query = _db.Properties.AsNoTracking()
            .Where(p => p.Status == PropertyStatus.Approved && !p.IsDeleted && !p.Agent.IsBlocked);

        if (f.LocationId.HasValue) query = query.Where(p => p.LocationId == f.LocationId);
        if (f.PropertyTypeId.HasValue) query = query.Where(p => p.PropertyTypeId == f.PropertyTypeId);
        if (f.ListingType.HasValue) query = query.Where(p => p.ListingType == f.ListingType);
        if (f.MinPrice.HasValue) query = query.Where(p => p.Price >= f.MinPrice);
        if (f.MaxPrice.HasValue) query = query.Where(p => p.Price <= f.MaxPrice);
        if (f.Bedrooms.HasValue) query = query.Where(p => p.Bedrooms == f.Bedrooms);

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * AppConstants.PageSize)
            .Take(AppConstants.PageSize)
            .Select(p => new PropertyListItemDto
            {
                Id = p.Id,
                Title = p.Title,
                Location = p.Location.Name + ", " + p.Location.City,
                ListingType = p.ListingType,
                Price = p.Price,
                Bedrooms = p.Bedrooms,
                Bathrooms = p.Bathrooms,
                AreaSqft = p.AreaSqft,
                MainImageUrl = p.Images.OrderByDescending(i => i.IsMain).Select(i => i.ImageUrl).FirstOrDefault()
            })
            .ToListAsync();

        return ServiceResult<PagedResult<PropertyListItemDto>>.Ok(new PagedResult<PropertyListItemDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = AppConstants.PageSize
        });
    }
}
