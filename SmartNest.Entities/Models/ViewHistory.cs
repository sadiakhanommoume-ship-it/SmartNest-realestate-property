namespace SmartNest.Entities.Models;

// Table: ViewHistories (saved automatically when a User opens a property)
public class ViewHistory
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;
    public DateTime ViewedAt { get; set; } = DateTime.UtcNow;
}
