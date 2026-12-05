namespace SmartNest.Entities.Models;

// Table: Favorites (unique per UserId + PropertyId)
public class Favorite
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
