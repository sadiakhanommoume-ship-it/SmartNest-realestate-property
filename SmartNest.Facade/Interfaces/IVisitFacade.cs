using SmartNest.Entities.Dtos;
using SmartNest.Entities.Enums;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Interfaces;

public interface IVisitFacade
{
    Task<ServiceResult<bool>> RequestAsync(string userId, VisitRequestDto dto);
    Task<List<VisitItemDto>> GetMineAsync(string userId);
    Task<ServiceResult<bool>> CancelMineAsync(string userId, int visitId);
    Task<List<VisitItemDto>> GetReceivedAsync(string agentId);
    Task<ServiceResult<bool>> UpdateStatusAsync(string agentId, int visitId, VisitStatus newStatus);   // Confirmed / Cancelled
}
