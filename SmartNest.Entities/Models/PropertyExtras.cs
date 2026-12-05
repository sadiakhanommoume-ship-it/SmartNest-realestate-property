using SmartNest.Entities.Enums;

namespace SmartNest.Entities.Models;

// Table: Amenities (Lift, Parking, Generator, Gas supply ...) - managed by Admin
public class Amenity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;   // unique
    public bool IsActive { get; set; } = true;
    public ICollection<PropertyAmenity> PropertyAmenities { get; set; } = new List<PropertyAmenity>();
}

// Table: PropertyAmenities (join table: which property has which amenity)
public class PropertyAmenity
{
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;
    public int AmenityId { get; set; }
    public Amenity Amenity { get; set; } = null!;
}

// Table: PropertyDocuments (deed, tax receipt and other papers of a property)
public class PropertyDocument
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;
    public string DocumentType { get; set; } = string.Empty;   // e.g. "Deed", "Tax receipt"
    public string FileUrl { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}

// Table: PropertyPriceHistories (every price change)
public class PropertyPriceHistory
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;
    public decimal OldPrice { get; set; }
    public decimal NewPrice { get; set; }
    public string? ChangedById { get; set; }
    public ApplicationUser? ChangedBy { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}

// Table: PropertyStatusHistories (who moved a property between Pending / Approved / Rejected, and why)
public class PropertyStatusHistory
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;
    public PropertyStatus FromStatus { get; set; }
    public PropertyStatus ToStatus { get; set; }
    public string? Reason { get; set; }
    public string? ChangedById { get; set; }
    public ApplicationUser? ChangedBy { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}

// Table: PropertyReports (a User reports a fake or spam listing)
public class PropertyReport
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;
    public string ReportedById { get; set; } = string.Empty;
    public ApplicationUser ReportedBy { get; set; } = null!;
    public string Reason { get; set; } = string.Empty;
    public string? Details { get; set; }
    public ReportStatus Status { get; set; } = ReportStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? ReviewedById { get; set; }
    public ApplicationUser? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
}
