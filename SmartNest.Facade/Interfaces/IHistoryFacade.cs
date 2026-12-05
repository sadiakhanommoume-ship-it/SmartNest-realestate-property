using SmartNest.Entities.Dtos;
using SmartNest.Entities.Enums;

namespace SmartNest.Facade.Interfaces;

// Writes the history / audit tables. Every method saves by itself.
public interface IHistoryFacade
{
    Task LogStatusChangeAsync(int propertyId, PropertyStatus from, PropertyStatus to, string? userId, string? reason);
    Task LogPriceChangeAsync(int propertyId, decimal oldPrice, decimal newPrice, string? userId);
    Task LogAuditAsync(string? userId, string action, string entityName, string? entityId, string? details = null);

    Task<List<AuditLogItemDto>> GetAuditLogsAsync(int take = 100);
    Task<List<StatusHistoryItemDto>> GetStatusHistoryAsync(int propertyId);
}
