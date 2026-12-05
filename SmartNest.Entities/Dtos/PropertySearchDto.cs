using SmartNest.Entities.Enums;

namespace SmartNest.Entities.Dtos;

public class PropertySearchDto
{
    public int? LocationId { get; set; }
    public int? PropertyTypeId { get; set; }
    public ListingType? ListingType { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? Bedrooms { get; set; }
    public int Page { get; set; } = 1;
}
