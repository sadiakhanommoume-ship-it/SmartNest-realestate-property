using System.ComponentModel.DataAnnotations;
using SmartNest.Entities.Enums;

namespace SmartNest.Entities.Dtos;

// ---------------- Property details ----------------
public class PropertyDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public int AreaSqft { get; set; }
    public ListingType ListingType { get; set; }
    public string Location { get; set; } = string.Empty;
    public string PropertyType { get; set; } = string.Empty;
    public int ViewCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<string> ImageUrls { get; set; } = new();
    public List<string> Amenities { get; set; } = new();

    public string AgentId { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public string? AgentPhone { get; set; }     // hidden from a Guest
    public string? AgentEmail { get; set; }     // hidden from a Guest

    public bool IsFavorite { get; set; }
    public bool CanContact { get; set; }        // true for a logged-in User
}

// ---------------- Favorites ----------------
public class FavoriteItemDto
{
    public int PropertyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public ListingType ListingType { get; set; }
    public decimal Price { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public int AreaSqft { get; set; }
    public string? MainImageUrl { get; set; }
}

// ---------------- Inquiries ----------------
public class SendInquiryDto
{
    public int PropertyId { get; set; }

    [Required(ErrorMessage = "Please write a message.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "The message must be between 10 and 500 characters.")]
    public string Message { get; set; } = string.Empty;
}

public class InquiryReplyDto
{
    public int Id { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public bool IsFromAgent { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class InquiryItemDto
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string PropertyTitle { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string SenderEmail { get; set; } = string.Empty;
    public string? SenderPhone { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<InquiryReplyDto> Replies { get; set; } = new();
}

// ---------------- Notifications ----------------
public class NotificationItemDto
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? LinkUrl { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ---------------- Reports (fake / spam listing) ----------------
public class ReportCreateDto
{
    public int PropertyId { get; set; }

    [Required(ErrorMessage = "Please choose a reason."), StringLength(200)]
    public string Reason { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Details { get; set; }
}

public class ReportItemDto
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string PropertyTitle { get; set; } = string.Empty;
    public string ReportedByName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string? Details { get; set; }
    public ReportStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ---------------- Site visits ----------------
public class VisitRequestDto
{
    public int PropertyId { get; set; }

    [Required(ErrorMessage = "Please choose a date and time.")]
    public DateTime PreferredDate { get; set; }

    [StringLength(500)]
    public string? Note { get; set; }
}

public class VisitItemDto
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string PropertyTitle { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? UserPhone { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public DateTime PreferredDate { get; set; }
    public string? Note { get; set; }
    public VisitStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ---------------- History / audit ----------------
public class AuditLogItemDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string? Details { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class StatusHistoryItemDto
{
    public PropertyStatus FromStatus { get; set; }
    public PropertyStatus ToStatus { get; set; }
    public string? Reason { get; set; }
    public string ChangedByName { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }
}
// ---------------- View history ----------------
public class ViewHistoryItemDto
{
    public int PropertyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public ListingType ListingType { get; set; }
    public decimal Price { get; set; }
    public string? MainImageUrl { get; set; }
    public DateTime ViewedAt { get; set; }
}