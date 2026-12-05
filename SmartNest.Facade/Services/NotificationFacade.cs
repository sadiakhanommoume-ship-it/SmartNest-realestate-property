using Microsoft.EntityFrameworkCore;
using SmartNest.DataAccess.Data;
using SmartNest.Entities.Dtos;
using SmartNest.Entities.Models;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Services;

public class NotificationFacade : INotificationFacade
{
    private readonly SmartNestDbContext _db;
    public NotificationFacade(SmartNestDbContext db) => _db = db;

    public async Task NotifyAsync(string userId, string typeName, string title, string message, string? linkUrl = null)
    {
        var type = await _db.NotificationTypes.FirstOrDefaultAsync(t => t.Name == typeName);
        if (type is null)
        {
            type = new NotificationType { Name = typeName };
            _db.NotificationTypes.Add(type);
        }

        _db.Notifications.Add(new Notification
        {
            UserId = userId,
            NotificationType = type,
            Title = Cut(title, 150),
            Message = Cut(message, 500),
            LinkUrl = linkUrl
        });
        await _db.SaveChangesAsync();
    }

    public Task<List<NotificationItemDto>> GetMineAsync(string userId, int take = 50) =>
        _db.Notifications.AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(take)
            .Select(n => new NotificationItemDto
            {
                Id = n.Id,
                Type = n.NotificationType.Name,
                Title = n.Title,
                Message = n.Message,
                LinkUrl = n.LinkUrl,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync();

    public Task<int> CountUnreadAsync(string userId) =>
        _db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);

    public async Task<ServiceResult<bool>> MarkReadAsync(string userId, int notificationId)
    {
        var n = await _db.Notifications.FirstOrDefaultAsync(x => x.Id == notificationId && x.UserId == userId);
        if (n is null) return ServiceResult<bool>.Fail("Notification not found.");
        n.IsRead = true;
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<bool>> MarkAllReadAsync(string userId)
    {
        var unread = await _db.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
        foreach (var n in unread) n.IsRead = true;
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true, "All notifications marked as read.");
    }

    private static string Cut(string text, int max) => text.Length <= max ? text : text.Substring(0, max);
}
