using Microsoft.EntityFrameworkCore;
using SmartNest.DataAccess.Data;
using SmartNest.Entities.Dtos;
using SmartNest.Entities.Enums;
using SmartNest.Entities.Models;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Services;

public class FavoriteFacade : IFavoriteFacade
{
    private readonly SmartNestDbContext _db;
    public FavoriteFacade(SmartNestDbContext db) => _db = db;

    public async Task<ServiceResult<bool>> AddAsync(string userId, int propertyId)
    {
        // Rule: only Approved properties can be added to favorites
        var available = await _db.Properties.AnyAsync(p =>
            p.Id == propertyId && !p.IsDeleted && p.Status == PropertyStatus.Approved && !p.Agent.IsBlocked);
        if (!available) return ServiceResult<bool>.Fail("This property is not available.");

        // Rule: a property can be added only once
        if (await _db.Favorites.AnyAsync(f => f.UserId == userId && f.PropertyId == propertyId))
            return ServiceResult<bool>.Fail("This property is already in your favorites.");

        _db.Favorites.Add(new Favorite { UserId = userId, PropertyId = propertyId });
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true, "Saved to favorites.");
    }

    public async Task<ServiceResult<bool>> RemoveAsync(string userId, int propertyId)
    {
        // "f.UserId == userId": a User can remove only his or her own favorites
        var fav = await _db.Favorites.FirstOrDefaultAsync(f => f.UserId == userId && f.PropertyId == propertyId);
        if (fav is null) return ServiceResult<bool>.Fail("This property is not in your favorites.");

        _db.Favorites.Remove(fav);
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true, "Removed from favorites.");
    }

    public Task<List<FavoriteItemDto>> GetMineAsync(string userId) =>
        _db.Favorites.AsNoTracking()
            .Where(f => f.UserId == userId && !f.Property.IsDeleted && f.Property.Status == PropertyStatus.Approved)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => new FavoriteItemDto
            {
                PropertyId = f.PropertyId,
                Title = f.Property.Title,
                Location = f.Property.Location.Name + ", " + f.Property.Location.City,
                ListingType = f.Property.ListingType,
                Price = f.Property.Price,
                Bedrooms = f.Property.Bedrooms,
                Bathrooms = f.Property.Bathrooms,
                AreaSqft = f.Property.AreaSqft,
                MainImageUrl = f.Property.Images.OrderByDescending(i => i.IsMain).Select(i => i.ImageUrl).FirstOrDefault()
            })
            .ToListAsync();
}
