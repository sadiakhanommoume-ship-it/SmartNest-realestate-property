using Microsoft.EntityFrameworkCore;
using SmartNest.DataAccess.Data;
using SmartNest.Entities.Dtos;
using SmartNest.Entities.Enums;
using SmartNest.Entities.Models;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Services;

public class InquiryFacade : IInquiryFacade
{
    private readonly SmartNestDbContext _db;
    private readonly INotificationFacade _notifications;

    public InquiryFacade(SmartNestDbContext db, INotificationFacade notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    // ---------------- User sends an inquiry ----------------
    public async Task<ServiceResult<bool>> SendAsync(string userId, SendInquiryDto dto)
    {
        var message = (dto.Message ?? string.Empty).Trim();
        if (message.Length < AppConstants.InquiryMinLength || message.Length > AppConstants.InquiryMaxLength)
            return ServiceResult<bool>.Fail($"The message must be between {AppConstants.InquiryMinLength} and {AppConstants.InquiryMaxLength} characters.");

        // Rule: only Approved properties can be enquired about
        var property = await _db.Properties.AsNoTracking()
            .Where(p => p.Id == dto.PropertyId && !p.IsDeleted && p.Status == PropertyStatus.Approved && !p.Agent.IsBlocked)
            .Select(p => new { p.Id, p.Title, p.AgentId })
            .FirstOrDefaultAsync();
        if (property is null) return ServiceResult<bool>.Fail("This property is not available.");

        // Rule: at most 3 inquiries for the same property in one day (stops spam)
        var today = DateTime.UtcNow.Date;
        var sentToday = await _db.Inquiries.CountAsync(i => i.UserId == userId && i.PropertyId == property.Id && i.CreatedAt >= today);
        if (sentToday >= AppConstants.MaxInquiriesPerPropertyPerDay)
            return ServiceResult<bool>.Fail($"You can send at most {AppConstants.MaxInquiriesPerPropertyPerDay} inquiries for the same property in one day.");

        _db.Inquiries.Add(new Inquiry { PropertyId = property.Id, UserId = userId, Message = message });
        await _db.SaveChangesAsync();

        await _notifications.NotifyAsync(property.AgentId, "NewInquiry",
            "New inquiry", $"Someone asked about \"{property.Title}\".", "/Agent/Inquiries");

        return ServiceResult<bool>.Ok(true, "Your inquiry was sent to the agent.");
    }

    // ---------------- Lists ----------------
    // a User sees only his or her own inquiries
    public Task<List<InquiryItemDto>> GetMineAsync(string userId) =>
        Query(_db.Inquiries.AsNoTracking().Where(i => i.UserId == userId));

    // an Agent sees only inquiries on his or her own properties
    public Task<List<InquiryItemDto>> GetReceivedAsync(string agentId) =>
        Query(_db.Inquiries.AsNoTracking().Where(i => i.Property.AgentId == agentId));

    public Task<List<InquiryItemDto>> GetAllAsync() =>
        Query(_db.Inquiries.AsNoTracking());

    private Task<List<InquiryItemDto>> Query(IQueryable<Inquiry> source) =>
        source.OrderByDescending(i => i.CreatedAt)
            .Select(i => new InquiryItemDto
            {
                Id = i.Id,
                PropertyId = i.PropertyId,
                PropertyTitle = i.Property.Title,
                SenderName = i.User.FullName,
                SenderEmail = i.User.Email ?? "",
                SenderPhone = i.User.PhoneNumber,
                Message = i.Message,
                CreatedAt = i.CreatedAt,
                Replies = _db.InquiryReplies
                    .Where(r => r.InquiryId == i.Id)
                    .OrderBy(r => r.CreatedAt)
                    .Select(r => new InquiryReplyDto
                    {
                        Id = r.Id,
                        SenderName = r.Sender.FullName,
                        IsFromAgent = r.SenderId == i.Property.AgentId,
                        Message = r.Message,
                        CreatedAt = r.CreatedAt
                    })
                    .ToList()
            })
            .ToListAsync();

    // ---------------- Agent replies ----------------
    public async Task<ServiceResult<bool>> ReplyAsync(string agentId, int inquiryId, string message)
    {
        message = (message ?? string.Empty).Trim();
        if (message.Length == 0) return ServiceResult<bool>.Fail("Please write a reply.");
        if (message.Length > AppConstants.InquiryMaxLength)
            return ServiceResult<bool>.Fail($"A reply can have at most {AppConstants.InquiryMaxLength} characters.");

        var inquiry = await _db.Inquiries.Include(i => i.Property)
            .FirstOrDefaultAsync(i => i.Id == inquiryId && i.Property.AgentId == agentId);   // only on the agent's own property
        if (inquiry is null) return ServiceResult<bool>.Fail("Inquiry not found.");

        _db.InquiryReplies.Add(new InquiryReply { InquiryId = inquiryId, SenderId = agentId, Message = message });
        await _db.SaveChangesAsync();

        await _notifications.NotifyAsync(inquiry.UserId, "InquiryReply",
            "The agent replied", $"You have a reply about \"{inquiry.Property.Title}\".", "/Inquiries");

        return ServiceResult<bool>.Ok(true, "Reply sent.");
    }
}
