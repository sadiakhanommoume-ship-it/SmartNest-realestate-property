namespace SmartNest.Entities.Models;

// Table: InquiryReplies (the Agent answers an Inquiry)
public class InquiryReply
{
    public int Id { get; set; }
    public int InquiryId { get; set; }
    public Inquiry Inquiry { get; set; } = null!;
    public string SenderId { get; set; } = string.Empty;
    public ApplicationUser Sender { get; set; } = null!;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// Table: NotificationTypes (PropertyApproved, PropertyRejected, NewInquiry ...)
public class NotificationType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;   // unique
    public string? Description { get; set; }
}

// Table: Notifications (messages shown to a person inside the website)
public class Notification
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public int NotificationTypeId { get; set; }
    public NotificationType NotificationType { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? LinkUrl { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
