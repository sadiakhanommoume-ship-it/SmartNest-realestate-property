using System.ComponentModel.DataAnnotations;
using SmartNest.Entities.Enums;

namespace SmartNest.Entities.Dtos;

// Used for both "Add property" and "Edit property"
public class PropertyCreateDto
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }

    [Range(0, 50)]
    public int Bedrooms { get; set; }

    [Range(0, 50)]
    public int Bathrooms { get; set; }

    [Range(1, 1000000, ErrorMessage = "Area is required.")]
    public int AreaSqft { get; set; }

    public ListingType ListingType { get; set; } = ListingType.Rent;

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a location.")]
    public int LocationId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a property type.")]
    public int PropertyTypeId { get; set; }
    // the amenities the agent ticks (ids from the Amenities table)
    public List<int> AmenityIds { get; set; } = new();
}
