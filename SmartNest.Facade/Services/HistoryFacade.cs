using Microsoft.EntityFrameworkCore;
using SmartNest.DataAccess.Data;
using SmartNest.Entities.Dtos;
using SmartNest.Entities.Enums;
using SmartNest.Entities.Models;
using SmartNest.Facade.Interfaces;

namespace SmartNest.Facade.Services;

public class HistoryFacade : IHistoryFacade
{
    private readonly SmartNestDbContext _db;
    public HistoryFacade(SmartNestDbContext db) => _db = db;

    public async Task LogStatusChangeAsync(int propertyId, PropertyStatus from, PropertyStatus to, string? userId, string? reason)
    {
        _db.PropertyStatusHistories.Add(new PropertyStatusHistory
        {
            PropertyId = propertyId,
            FromStatus = from,
            ToStatus = to,
            ChangedById = userId,
            Reason = Cut(reason, 500)
        });
        await _db.SaveChangesAsync();
    }

    public async Task LogPriceChangeAsync(int propertyId, decimal oldPrice, decimal newPrice, string? userId)
    {
        _db.PropertyPriceHistories.Add(new PropertyPriceHistory
        {
            PropertyId = propertyId,
            OldPrice = oldPrice,
            NewPrice = newPrice,
            ChangedById = userId
        });
        await _db.SaveChangesAsync();
    }

    public async Task LogAuditAsync(string? userId, string action, string entityName, string? entityId, string? details = null)
    {
        _db.AuditLogs.Add(new AuditLog
        {
            UserId = userId,
            Action = Cut(action, 100)!,
            EntityName = Cut(entityName, 100)!,
            EntityId = Cut(entityId, 100),
            Details = Cut(details, 1000)
        });
        await _db.SaveChangesAsync();
    }

    public Task<List<AuditLogItemDto>> GetAuditLogsAsync(int take = 100) =>
        _db.AuditLogs.AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .Take(take)
            .Select(a => new AuditLogItemDto
            {
                Id = a.Id,
                UserName = a.User != null ? a.User.FullName : "System",
                Action = a.Action,
                EntityName = a.EntityName,
                EntityId = a.EntityId,
                Details = a.Details,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync();

    public Task<List<StatusHistoryItemDto>> GetStatusHistoryAsync(int propertyId) =>
        _db.PropertyStatusHistories.AsNoTracking()
            .Where(h => h.PropertyId == propertyId)
            .OrderByDescending(h => h.ChangedAt)
            .Select(h => new StatusHistoryItemDto
            {
                FromStatus = h.FromStatus,
                ToStatus = h.ToStatus,
                Reason = h.Reason,
                ChangedByName = h.ChangedBy != null ? h.ChangedBy.FullName : "System",
                ChangedAt = h.ChangedAt
            })
            .ToListAsync();

    private static string? Cut(string? text, int max) =>
        text is null ? null : (text.Length <= max ? text : text.Substring(0, max));
}
