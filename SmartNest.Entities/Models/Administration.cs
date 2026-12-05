namespace SmartNest.Entities.Models;

// Table: AuditLogs (important actions: block user, delete property, approve ...)
public class AuditLog
{
    public int Id { get; set; }
    public string? UserId { get; set; }          // who did it (null = system)
    public ApplicationUser? User { get; set; }
    public string Action { get; set; } = string.Empty;       // e.g. "BlockUser"
    public string EntityName { get; set; } = string.Empty;   // e.g. "Property"
    public string? EntityId { get; set; }
    public string? Details { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// Table: ContactMessages ("Contact us" form)
public class ContactMessage
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
