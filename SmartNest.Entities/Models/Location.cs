namespace SmartNest.Entities.Models;

// Table: Locations (managed by Admin). Example: Name = "Mirpur 10", City = "Dhaka"
public class Location
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;   // unique
    public string City { get; set; } = string.Empty;   // city name as text (kept for the existing screens)

    // Link to the Cities table (Division -> City -> Location). Optional, filled by the seeder for known cities.
    public int? CityId { get; set; }
    public City? CityInfo { get; set; }

    public ICollection<Property> Properties { get; set; } = new List<Property>();
}
