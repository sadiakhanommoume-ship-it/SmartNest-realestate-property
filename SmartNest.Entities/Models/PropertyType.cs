namespace SmartNest.Entities.Models;

// Table: PropertyTypes (managed by Admin). Flat, House, Land, Commercial
public class PropertyType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;   // unique

    public ICollection<Property> Properties { get; set; } = new List<Property>();
}
