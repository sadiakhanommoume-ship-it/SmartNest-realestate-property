using Microsoft.EntityFrameworkCore;
using SmartNest.DataAccess.Data;
using SmartNest.Entities.Dtos;
using SmartNest.Entities.Enums;
using SmartNest.Entities.Models;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Services;

public class PropertyDetailFacade : IPropertyDetailFacade
{
    private readonly SmartNestDbContext _db;
    public PropertyDetailFacade(SmartNestDbContext db) => _db = db;

    public async Task<ServiceResult<PropertyDetailDto>> GetDetailAsync(int propertyId, string? userId, bool isUser)
    {
        // Only Approved, not-deleted properties of non-blocked agents are public
        var dto = await _db.Properties.AsNoTracking()
            .Where(p => p.Id == propertyId && !p.IsDeleted && p.Status == PropertyStatus.Approved && !p.Agent.IsBlocked)
            .Select(p => new PropertyDetailDto
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                Price = p.Price,
                Bedrooms = p.Bedrooms,
                Bathrooms = p.Bathrooms,
                AreaSqft = p.AreaSqft,
                ListingType = p.ListingType,
                Location = p.Location.Name + ", " + p.Location.City,
                PropertyType = p.PropertyType.Name,
                ViewCount = p.ViewCount,
                CreatedAt = p.CreatedAt,
                ImageUrls = p.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.Id).Select(i => i.ImageUrl).ToList(),
                Amenities = _db.PropertyAmenities.Where(a => a.PropertyId == p.Id).Select(a => a.Amenity.Name).ToList(),
                AgentId = p.AgentId,
                AgentName = p.Agent.FullName,
                AgentPhone = p.Agent.PhoneNumber,
                AgentEmail = p.Agent.Email
            })
            .FirstOrDefaultAsync();

        if (dto is null) return ServiceResult<PropertyDetailDto>.Fail("Property not found.");

        // Rule: the agent's phone and email are shown only after login
        if (userId is null)
        {
            dto.AgentPhone = null;
            dto.AgentEmail = null;
        }
        dto.CanContact = isUser;

        // Count the view (Guests and Users; not the Agent / Admin looking at a listing)
        if (userId is null || isUser)
        {
            await _db.Properties.Where(p => p.Id == propertyId)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.ViewCount, p => p.ViewCount + 1));
            dto.ViewCount++;
        }

        if (isUser && userId is not null)
        {
            // Rule: opening a property saves it in the User's view history (once per hour, so refreshing does not spam)
            var since = DateTime.UtcNow.AddHours(-1);
            var seenRecently = await _db.ViewHistories.AnyAsync(v => v.UserId == userId && v.PropertyId == propertyId && v.ViewedAt >= since);
            if (!seenRecently)
            {
                _db.ViewHistories.Add(new ViewHistory { UserId = userId, PropertyId = propertyId });
                await _db.SaveChangesAsync();
            }

            dto.IsFavorite = await _db.Favorites.AnyAsync(f => f.UserId == userId && f.PropertyId == propertyId);
        }

        return ServiceResult<PropertyDetailDto>.Ok(dto);
    }
    public async Task<List<ViewHistoryItemDto>> GetViewHistoryAsync(string userId, int take = 50)
    {
        // a User sees only his or her own history, and only properties that are still public
        var rows = await _db.ViewHistories.AsNoTracking()
            .Where(v => v.UserId == userId && !v.Property.IsDeleted && v.Property.Status == PropertyStatus.Approved)
            .OrderByDescending(v => v.ViewedAt)
            .Take(200)
            .Select(v => new ViewHistoryItemDto
            {
                PropertyId = v.PropertyId,
                Title = v.Property.Title,
                Location = v.Property.Location.Name + ", " + v.Property.Location.City,
                ListingType = v.Property.ListingType,
                Price = v.Property.Price,
                MainImageUrl = v.Property.Images.OrderByDescending(i => i.IsMain).Select(i => i.ImageUrl).FirstOrDefault(),
                ViewedAt = v.ViewedAt
            })
            .ToListAsync();

        // the same property opened many times is shown once (the latest time)
        return rows.GroupBy(r => r.PropertyId).Select(g => g.First()).Take(take).ToList();
    }
}
