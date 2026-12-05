namespace SmartNest.Entities.Models;

// Table: AiSearchLogs (the sentence a User typed and the filters the AI found)
public class AiSearchLog
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public string QueryText { get; set; } = string.Empty;
    public string? ParsedFiltersJson { get; set; }
    public int ResultCount { get; set; }
    public bool UsedFallback { get; set; }    // true if the AI failed and normal search was used
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// Table: AiDescriptionLogs (keywords an Agent gave and the description the AI wrote)
public class AiDescriptionLog
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public int? PropertyId { get; set; }
    public Property? Property { get; set; }
    public string Keywords { get; set; } = string.Empty;
    public string GeneratedText { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// Table: AiRecommendations (which property was suggested to which User, and why)
public class AiRecommendation
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;
    public string Reason { get; set; } = string.Empty;
    public double Score { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
