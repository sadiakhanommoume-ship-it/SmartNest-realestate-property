using SmartNest.Entities.Enums;

namespace SmartNest.Entities.Dtos;

public class PropertyListItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public ListingType ListingType { get; set; }
    public decimal Price { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public int AreaSqft { get; set; }
    public string? MainImageUrl { get; set; }
}
