using Microsoft.EntityFrameworkCore;
using SmartNest.DataAccess.Data;
using SmartNest.Entities.Dtos;
using SmartNest.Entities.Enums;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Services;

public class AdminFacade : IAdminFacade
{
    private readonly SmartNestDbContext _db;
    private readonly IHistoryFacade _history;
    private readonly INotificationFacade _notifications;

    public AdminFacade(SmartNestDbContext db, IHistoryFacade history, INotificationFacade notifications)
    {
        _db = db;
        _history = history;
        _notifications = notifications;
    }

    // ---------------- Dashboard ----------------
    public async Task<ServiceResult<AdminDashboardDto>> GetDashboardAsync()
    {
        var props = _db.Properties.AsNoTracking().Where(p => !p.IsDeleted);

        var agentRoleId = await _db.Roles.Where(r => r.Name == Roles.Agent).Select(r => r.Id).FirstOrDefaultAsync();

        var dto = new AdminDashboardDto
        {
            TotalUsers = await _db.Users.CountAsync(),
            Agents = agentRoleId == null ? 0 : await _db.UserRoles.CountAsync(ur => ur.RoleId == agentRoleId),
            TotalProperties = await props.CountAsync(),
            Pending = await PendingQuery().CountAsync(),
            Approved = await props.CountAsync(p => p.Status == PropertyStatus.Approved),
            Rejected = await props.CountAsync(p => p.Status == PropertyStatus.Rejected),
            Inquiries = await _db.Inquiries.CountAsync(),
            BlockedUsers = await _db.Users.CountAsync(u => u.IsBlocked)
        };

        // "Properties added in the last 7 days" chart (days with 0 are filled in)
        var today = DateTime.UtcNow.Date;
        var from = today.AddDays(-6);
        var grouped = await props.Where(p => p.CreatedAt >= from)
            .GroupBy(p => p.CreatedAt.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync();

        for (var i = 0; i < 7; i++)
        {
            var day = from.AddDays(i);
            dto.AddedLast7Days.Add(new DailyCountDto
            {
                Date = day,
                Count = grouped.FirstOrDefault(g => g.Date == day)?.Count ?? 0
            });
        }

        dto.LatestPending = await PendingQuery().Take(5).ToListAsync();
        return ServiceResult<AdminDashboardDto>.Ok(dto);
    }

    // ---------------- Pending list ----------------
    public async Task<ServiceResult<List<PendingPropertyDto>>> GetPendingPropertiesAsync() =>
        ServiceResult<List<PendingPropertyDto>>.Ok(await PendingQuery().ToListAsync());

    private IQueryable<PendingPropertyDto> PendingQuery() =>
        _db.Properties.AsNoTracking()
            .Where(p => !p.IsDeleted && p.Status == PropertyStatus.Pending
                        // properties whose listing fee is unpaid are not ready for the Admin yet
                        && !_db.ListingPayments.Any(x => x.PropertyId == p.Id && x.Status != PaymentStatus.Paid))
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PendingPropertyDto
            {
                Id = p.Id,
                Title = p.Title,
                AgentName = p.Agent.FullName,
                Location = p.Location.Name,
                Price = p.Price,
                CreatedAt = p.CreatedAt
            });

    // ---------------- Get All (with optional status filter) ----------------
    public async Task<ServiceResult<List<AdminPropertyListItemDto>>> GetAllPropertiesAsync(PropertyStatus? status)
    {
        var query = _db.Properties.AsNoTracking().Where(p => !p.IsDeleted);   // only active (not soft-deleted)
        if (status.HasValue) query = query.Where(p => p.Status == status);

        var list = await query.OrderByDescending(p => p.CreatedAt)
            .Select(p => new AdminPropertyListItemDto
            {
                Id = p.Id,
                Title = p.Title,
                AgentName = p.Agent.FullName,
                Location = p.Location.Name,
                Price = p.Price,
                Status = p.Status,
                CreatedAt = p.CreatedAt
            }).ToListAsync();

        return ServiceResult<List<AdminPropertyListItemDto>>.Ok(list);
    }

    // ---------------- Deleted (soft-deleted) properties ----------------
    public async Task<ServiceResult<List<AdminPropertyListItemDto>>> GetDeletedPropertiesAsync()
    {
        var list = await _db.Properties.AsNoTracking()
            .Where(p => p.IsDeleted)
            .OrderByDescending(p => p.UpdatedAt ?? p.CreatedAt)
            .Select(p => new AdminPropertyListItemDto
            {
                Id = p.Id,
                Title = p.Title,
                AgentName = p.Agent.FullName,
                Location = p.Location.Name,
                Price = p.Price,
                Status = p.Status,
                CreatedAt = p.CreatedAt
            }).ToListAsync();
        return ServiceResult<List<AdminPropertyListItemDto>>.Ok(list);
    }

    // ---------------- Get By Id ----------------
    public async Task<ServiceResult<AdminPropertyDetailDto>> GetPropertyByIdAsync(int propertyId)
    {
        var dto = await _db.Properties.AsNoTracking()
            .Where(p => p.Id == propertyId && !p.IsDeleted)
            .Select(p => new AdminPropertyDetailDto
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                Price = p.Price,
                Bedrooms = p.Bedrooms,
                Bathrooms = p.Bathrooms,
                AreaSqft = p.AreaSqft,
                ListingType = p.ListingType,
                Status = p.Status,
                RejectionReason = p.RejectionReason,
                Location = p.Location.Name + ", " + p.Location.City,
                PropertyType = p.PropertyType.Name,
                AgentName = p.Agent.FullName,
                AgentEmail = p.Agent.Email ?? "",
                AgentPhone = p.Agent.PhoneNumber,
                CreatedAt = p.CreatedAt,
                ApprovedAt = p.ApprovedAt,
                ImageUrls = p.Images.OrderByDescending(i => i.IsMain).Select(i => i.ImageUrl).ToList()
            })
            .FirstOrDefaultAsync();

        if (dto is null) return ServiceResult<AdminPropertyDetailDto>.Fail("Property not found.");

        var payments = await _db.ListingPayments.AsNoTracking().Where(x => x.PropertyId == propertyId).ToListAsync();
        dto.FeeInfo = payments.Count == 0 ? "Free (first listing)"
                    : payments.Any(x => x.Status == PaymentStatus.Paid) ? $"Paid (BDT {payments.First().Amount:N0})"
                    : $"Unpaid (BDT {payments.First().Amount:N0})";

        return ServiceResult<AdminPropertyDetailDto>.Ok(dto);
    }

    // ---------------- Approve / Reject ----------------
    public async Task<ServiceResult<bool>> ApproveAsync(int propertyId, string adminId)
    {
        var p = await _db.Properties.FirstOrDefaultAsync(x => x.Id == propertyId && !x.IsDeleted);
        if (p is null) return ServiceResult<bool>.Fail("Property not found.");
        if (p.Status != PropertyStatus.Pending) return ServiceResult<bool>.Fail("Only Pending properties can be approved.");

        // Rule: a property whose listing fee is not paid cannot be approved
        if (await _db.ListingPayments.AnyAsync(x => x.PropertyId == propertyId && x.Status != PaymentStatus.Paid))
            return ServiceResult<bool>.Fail("The agent has not paid the listing fee for this property yet.");

        p.Status = PropertyStatus.Approved;
        p.RejectionReason = null;
        p.ApprovedById = adminId;              // rule: system saves who approved ...
        p.ApprovedAt = DateTime.UtcNow;        // ... and when
        await _db.SaveChangesAsync();

        await _history.LogStatusChangeAsync(p.Id, PropertyStatus.Pending, PropertyStatus.Approved, adminId, null);
        await _history.LogAuditAsync(adminId, "ApproveProperty", "Property", p.Id.ToString(), p.Title);
        await _notifications.NotifyAsync(p.AgentId, "PropertyApproved",
            "Property approved", $"Your property \"{p.Title}\" was approved and is now public.", "/Agent/Dashboard");

        return ServiceResult<bool>.Ok(true, "Property approved. It is now public.");
    }

    public async Task<ServiceResult<bool>> RejectAsync(int propertyId, string reason, string? adminId = null)
    {
        if (string.IsNullOrWhiteSpace(reason)) return ServiceResult<bool>.Fail("A rejection reason is required.");

        var p = await _db.Properties.FirstOrDefaultAsync(x => x.Id == propertyId && !x.IsDeleted);
        if (p is null) return ServiceResult<bool>.Fail("Property not found.");
        if (p.Status != PropertyStatus.Pending) return ServiceResult<bool>.Fail("Only Pending properties can be rejected.");

        p.Status = PropertyStatus.Rejected;
        p.RejectionReason = reason.Trim();
        p.ApprovedById = null;
        p.ApprovedAt = null;
        await _db.SaveChangesAsync();

        await _history.LogStatusChangeAsync(p.Id, PropertyStatus.Pending, PropertyStatus.Rejected, adminId, p.RejectionReason);
        await _history.LogAuditAsync(adminId, "RejectProperty", "Property", p.Id.ToString(), p.RejectionReason);
        await _notifications.NotifyAsync(p.AgentId, "PropertyRejected",
            "Property rejected", $"Your property \"{p.Title}\" was rejected. Reason: {p.RejectionReason}", "/Agent/Dashboard");

        return ServiceResult<bool>.Ok(true, "Property rejected. The agent can see the reason.");
    }

    // ---------------- Delete any property (fake / spam) ----------------
    public async Task<ServiceResult<bool>> DeletePropertyAsync(int propertyId, string? adminId = null)
    {
        var p = await _db.Properties.FirstOrDefaultAsync(x => x.Id == propertyId && !x.IsDeleted);
        if (p is null) return ServiceResult<bool>.Fail("Property not found.");

        p.IsDeleted = true;   // soft delete
        p.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await _history.LogAuditAsync(adminId, "DeleteProperty", "Property", p.Id.ToString(), p.Title);
        return ServiceResult<bool>.Ok(true, "Property deleted.");
    }

    // ---------------- Users ----------------
    public async Task<ServiceResult<List<AdminUserDto>>> GetUsersAsync(string? role, bool blockedOnly = false)
    {
        var query =
            from u in _db.Users.AsNoTracking()
            join ur in _db.UserRoles on u.Id equals ur.UserId into urs
            from ur in urs.DefaultIfEmpty()
            join r in _db.Roles on ur.RoleId equals r.Id into rs
            from r in rs.DefaultIfEmpty()
            select new AdminUserDto
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? "",
                Phone = u.PhoneNumber,
                Role = r != null ? r.Name ?? "" : "",
                IsBlocked = u.IsBlocked,
                CreatedAt = u.CreatedAt
            };

        if (!string.IsNullOrWhiteSpace(role))
            query = query.Where(x => x.Role == role);
        if (blockedOnly)
            query = query.Where(x => x.IsBlocked);

        return ServiceResult<List<AdminUserDto>>.Ok(await query.OrderByDescending(x => x.CreatedAt).ToListAsync());
    }

    public async Task<ServiceResult<bool>> SetBlockedAsync(string userId, string adminId, bool blocked)
    {
        if (blocked && userId == adminId)   // rule: Admin cannot block his or her own account
            return ServiceResult<bool>.Fail("You cannot block your own account.");

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null) return ServiceResult<bool>.Fail("User not found.");

        user.IsBlocked = blocked;
        await _db.SaveChangesAsync();

        await _history.LogAuditAsync(adminId, blocked ? "BlockUser" : "UnblockUser", "User", userId, user.Email);
        return ServiceResult<bool>.Ok(true, blocked ? "User blocked." : "User unblocked.");
    }
}
