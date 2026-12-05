using SmartNest.Entities.Dtos;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Interfaces;

public interface INotificationFacade
{
    // typeName e.g. "PropertyApproved". The type is created if it does not exist yet.
    Task NotifyAsync(string userId, string typeName, string title, string message, string? linkUrl = null);
    Task<List<NotificationItemDto>> GetMineAsync(string userId, int take = 50);
    Task<int> CountUnreadAsync(string userId);
    Task<ServiceResult<bool>> MarkReadAsync(string userId, int notificationId);
    Task<ServiceResult<bool>> MarkAllReadAsync(string userId);
}
