using SmartNest.Entities.Enums;

namespace SmartNest.Entities.Dtos;

public class AdminPropertyListItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public PropertyStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminPropertyDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public int AreaSqft { get; set; }
    public ListingType ListingType { get; set; }
    public PropertyStatus Status { get; set; }
    public string? RejectionReason { get; set; }
    public string Location { get; set; } = string.Empty;
    public string PropertyType { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public string AgentEmail { get; set; } = string.Empty;
    public string? AgentPhone { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public List<string> ImageUrls { get; set; } = new();
    public string FeeInfo { get; set; } = string.Empty;   // Free (first listing) / Paid / Unpaid
}
