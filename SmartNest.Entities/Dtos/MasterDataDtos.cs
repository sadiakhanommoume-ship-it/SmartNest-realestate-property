using System.ComponentModel.DataAnnotations;

namespace SmartNest.Entities.Dtos;

public class LocationDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}

public class LocationSaveDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;
}

public class PropertyTypeSaveDto
{
    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;
}

public class CityDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DivisionId { get; set; }
    public string DivisionName { get; set; } = string.Empty;
    public int AreaCount { get; set; }      // how many Locations (areas) belong to this city
}

public class CitySaveDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a division.")]
    public int DivisionId { get; set; }
}
public class AmenityDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int UsedCount { get; set; }      // how many properties use this amenity
}

public class AmenitySaveDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
