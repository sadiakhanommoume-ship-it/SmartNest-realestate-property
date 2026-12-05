using Microsoft.EntityFrameworkCore;
using SmartNest.DataAccess.Data;
using SmartNest.Entities.Dtos;
using SmartNest.Entities.Enums;
using SmartNest.Entities.Models;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Services;

public class ReportFacade : IReportFacade
{
    private readonly SmartNestDbContext _db;
    private readonly IHistoryFacade _history;

    public ReportFacade(SmartNestDbContext db, IHistoryFacade history)
    {
        _db = db;
        _history = history;
    }

    // ---------------- User reports a fake / spam listing ----------------
    public async Task<ServiceResult<bool>> CreateAsync(string userId, ReportCreateDto dto)
    {
        var reason = (dto.Reason ?? string.Empty).Trim();
        if (reason.Length == 0) return ServiceResult<bool>.Fail("Please choose a reason.");

        var exists = await _db.Properties.AnyAsync(p => p.Id == dto.PropertyId && !p.IsDeleted && p.Status == PropertyStatus.Approved);
        if (!exists) return ServiceResult<bool>.Fail("This property is not available.");

        // one open report per user per property (stops repeated reporting)
        if (await _db.PropertyReports.AnyAsync(r => r.PropertyId == dto.PropertyId && r.ReportedById == userId && r.Status == ReportStatus.Open))
            return ServiceResult<bool>.Fail("You have already reported this property. The Admin will review it.");

        _db.PropertyReports.Add(new PropertyReport
        {
            PropertyId = dto.PropertyId,
            ReportedById = userId,
            Reason = reason.Length > 200 ? reason.Substring(0, 200) : reason,
            Details = string.IsNullOrWhiteSpace(dto.Details) ? null : dto.Details.Trim()
        });
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true, "Thank you. The Admin will review your report.");
    }

    // ---------------- Admin: Get All ----------------
    public Task<List<ReportItemDto>> GetAllAsync(ReportStatus? status)
    {
        var query = _db.PropertyReports.AsNoTracking().AsQueryable();
        if (status.HasValue) query = query.Where(r => r.Status == status);

        return query.OrderBy(r => r.Status).ThenByDescending(r => r.CreatedAt)
            .Select(r => new ReportItemDto
            {
                Id = r.Id,
                PropertyId = r.PropertyId,
                PropertyTitle = r.Property.Title,
                ReportedByName = r.ReportedBy.FullName,
                Reason = r.Reason,
                Details = r.Details,
                Status = r.Status,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();
    }

    // ---------------- Admin: mark Reviewed or Dismissed ----------------
    public async Task<ServiceResult<bool>> ReviewAsync(string adminId, int reportId, ReportStatus newStatus)
    {
        if (newStatus == ReportStatus.Open) return ServiceResult<bool>.Fail("Choose Reviewed or Dismissed.");

        var report = await _db.PropertyReports.FirstOrDefaultAsync(r => r.Id == reportId);
        if (report is null) return ServiceResult<bool>.Fail("Report not found.");

        report.Status = newStatus;
        report.ReviewedById = adminId;
        report.ReviewedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await _history.LogAuditAsync(adminId, "ReviewReport", "PropertyReport", reportId.ToString(), $"Marked {newStatus}");
        return ServiceResult<bool>.Ok(true, $"Report marked as {newStatus}.");
    }
}
