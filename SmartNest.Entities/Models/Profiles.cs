using SmartNest.Entities.Enums;

namespace SmartNest.Entities.Models;

// Table: AgentProfiles (one profile per Agent)
public class AgentProfile
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;   // unique
    public ApplicationUser User { get; set; } = null!;
    public string? AgencyName { get; set; }
    public string? LicenseNumber { get; set; }
    public string? Bio { get; set; }
    public string? PhotoUrl { get; set; }
    public int YearsOfExperience { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// Table: UserPreferences (what a User is looking for - used by AI recommendation)
public class UserPreference
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;   // unique
    public ApplicationUser User { get; set; } = null!;
    public decimal? MinBudget { get; set; }
    public decimal? MaxBudget { get; set; }
    public int? PreferredLocationId { get; set; }
    public Location? PreferredLocation { get; set; }
    public int? PreferredPropertyTypeId { get; set; }
    public PropertyType? PreferredPropertyType { get; set; }
    public int? PreferredBedrooms { get; set; }
    public ListingType? PreferredListingType { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

// Table: AgentReviews (rating 1-5 + comment for an Agent)
public class AgentReview
{
    public int Id { get; set; }
    public string AgentId { get; set; } = string.Empty;
    public ApplicationUser Agent { get; set; } = null!;
    public string ReviewerId { get; set; } = string.Empty;
    public ApplicationUser Reviewer { get; set; } = null!;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// Table: SavedSearches (a User saves a search to run again)
public class SavedSearch
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string? SearchText { get; set; }
    public string? FilterJson { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// Table: SiteVisitRequests (a User asks to visit a property)
public class SiteVisitRequest
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public DateTime PreferredDate { get; set; }
    public string? Note { get; set; }
    public VisitStatus Status { get; set; } = VisitStatus.Requested;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
