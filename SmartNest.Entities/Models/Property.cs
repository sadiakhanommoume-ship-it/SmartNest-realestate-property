using SmartNest.Entities.Enums;

namespace SmartNest.Entities.Models;

// Table: Properties
public class Property
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public int AreaSqft { get; set; }
    public ListingType ListingType { get; set; }

    public PropertyStatus Status { get; set; } = PropertyStatus.Pending;   // new property = Pending
    public string? RejectionReason { get; set; }

    public int LocationId { get; set; }
    public Location Location { get; set; } = null!;

    public int PropertyTypeId { get; set; }
    public PropertyType PropertyType { get; set; } = null!;

    public string AgentId { get; set; } = string.Empty;
    public ApplicationUser Agent { get; set; } = null!;

    // who approved / when (requirement: system saves this)
    public string? ApprovedById { get; set; }
    public ApplicationUser? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }

    public bool IsDeleted { get; set; }          // soft delete
    public int ViewCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<PropertyImage> Images { get; set; } = new List<PropertyImage>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<Inquiry> Inquiries { get; set; } = new List<Inquiry>();
    public ICollection<ViewHistory> ViewHistories { get; set; } = new List<ViewHistory>();
}
