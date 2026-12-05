using SmartNest.Entities.Enums;

namespace SmartNest.Entities.Models;

// Table: AiUsageLogs (used for the rate limit: 20 smart searches / 10 descriptions per hour)
public class AiUsageLog
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public AiFeature Feature { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
