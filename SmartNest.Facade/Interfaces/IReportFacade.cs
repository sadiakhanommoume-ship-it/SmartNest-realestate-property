using SmartNest.Entities.Dtos;
using SmartNest.Entities.Enums;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Interfaces;

public interface IReportFacade
{
    Task<ServiceResult<bool>> CreateAsync(string userId, ReportCreateDto dto);          // User reports a listing
    Task<List<ReportItemDto>> GetAllAsync(ReportStatus? status);                          // Admin: Get All
    Task<ServiceResult<bool>> ReviewAsync(string adminId, int reportId, ReportStatus newStatus);   // Admin: Reviewed / Dismissed
}
