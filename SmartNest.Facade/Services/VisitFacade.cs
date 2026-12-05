using Microsoft.EntityFrameworkCore;
using SmartNest.DataAccess.Data;
using SmartNest.Entities.Dtos;
using SmartNest.Entities.Enums;
using SmartNest.Entities.Models;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Services;

public class VisitFacade : IVisitFacade
{
    private readonly SmartNestDbContext _db;
    private readonly INotificationFacade _notifications;

    public VisitFacade(SmartNestDbContext db, INotificationFacade notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    // ---------------- User asks to visit a property ----------------
    public async Task<ServiceResult<bool>> RequestAsync(string userId, VisitRequestDto dto)
    {
        if (dto.PreferredDate <= DateTime.Now)
            return ServiceResult<bool>.Fail("Please choose a date and time in the future.");

        var property = await _db.Properties.AsNoTracking()
            .Where(p => p.Id == dto.PropertyId && !p.IsDeleted && p.Status == PropertyStatus.Approved && !p.Agent.IsBlocked)
            .Select(p => new { p.Id, p.Title, p.AgentId })
            .FirstOrDefaultAsync();
        if (property is null) return ServiceResult<bool>.Fail("This property is not available.");

        // one active request per user per property
        var active = await _db.SiteVisitRequests.AnyAsync(v => v.UserId == userId && v.PropertyId == property.Id
            && (v.Status == VisitStatus.Requested || v.Status == VisitStatus.Confirmed));
        if (active) return ServiceResult<bool>.Fail("You already have an active visit request for this property.");

        _db.SiteVisitRequests.Add(new SiteVisitRequest
        {
            PropertyId = property.Id,
            UserId = userId,
            PreferredDate = dto.PreferredDate,
            Note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim()
        });
        await _db.SaveChangesAsync();

        await _notifications.NotifyAsync(property.AgentId, "VisitRequested",
            "New visit request", $"Someone wants to visit \"{property.Title}\".", "/Agent/Visits");

        return ServiceResult<bool>.Ok(true, "Visit request sent. The agent will confirm it.");
    }

    // ---------------- Lists ----------------
    public Task<List<VisitItemDto>> GetMineAsync(string userId) =>
        Query(_db.SiteVisitRequests.AsNoTracking().Where(v => v.UserId == userId));

    public Task<List<VisitItemDto>> GetReceivedAsync(string agentId) =>
        Query(_db.SiteVisitRequests.AsNoTracking().Where(v => v.Property.AgentId == agentId));

    private static Task<List<VisitItemDto>> Query(IQueryable<SiteVisitRequest> source) =>
        source.OrderByDescending(v => v.CreatedAt)
            .Select(v => new VisitItemDto
            {
                Id = v.Id,
                PropertyId = v.PropertyId,
                PropertyTitle = v.Property.Title,
                UserName = v.User.FullName,
                UserPhone = v.User.PhoneNumber,
                AgentName = v.Property.Agent.FullName,
                PreferredDate = v.PreferredDate,
                Note = v.Note,
                Status = v.Status,
                CreatedAt = v.CreatedAt
            })
            .ToListAsync();

    // ---------------- User cancels his / her own request ----------------
    public async Task<ServiceResult<bool>> CancelMineAsync(string userId, int visitId)
    {
        var visit = await _db.SiteVisitRequests.FirstOrDefaultAsync(v => v.Id == visitId && v.UserId == userId);
        if (visit is null) return ServiceResult<bool>.Fail("Visit request not found.");
        if (visit.Status == VisitStatus.Cancelled || visit.Status == VisitStatus.Completed)
            return ServiceResult<bool>.Fail("This visit can no longer be cancelled.");

        visit.Status = VisitStatus.Cancelled;
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true, "Visit request cancelled.");
    }

    // ---------------- Agent confirms or cancels ----------------
    public async Task<ServiceResult<bool>> UpdateStatusAsync(string agentId, int visitId, VisitStatus newStatus)
    {
        if (newStatus != VisitStatus.Confirmed && newStatus != VisitStatus.Cancelled)
            return ServiceResult<bool>.Fail("Choose Confirmed or Cancelled.");

        var visit = await _db.SiteVisitRequests.Include(v => v.Property)
            .FirstOrDefaultAsync(v => v.Id == visitId && v.Property.AgentId == agentId);   // only on the agent's own property
        if (visit is null) return ServiceResult<bool>.Fail("Visit request not found.");
        if (visit.Status == VisitStatus.Cancelled || visit.Status == VisitStatus.Completed)
            return ServiceResult<bool>.Fail("This request is already closed.");

        visit.Status = newStatus;
        await _db.SaveChangesAsync();

        var confirmed = newStatus == VisitStatus.Confirmed;
        await _notifications.NotifyAsync(visit.UserId,
            confirmed ? "VisitConfirmed" : "VisitCancelled",
            confirmed ? "Visit confirmed" : "Visit cancelled",
            $"Your visit request for \"{visit.Property.Title}\" was {(confirmed ? "confirmed" : "cancelled")} by the agent.",
            "/Visits");

        return ServiceResult<bool>.Ok(true, confirmed ? "Visit confirmed." : "Visit cancelled.");
    }
}
