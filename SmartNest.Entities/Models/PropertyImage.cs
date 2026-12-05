namespace SmartNest.Entities.Models;

// Table: PropertyImages (max 10 per property, JPG/PNG, max 5 MB)
public class PropertyImage
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;

    public string ImageUrl { get; set; } = string.Empty;   // e.g. /uploads/abc123.jpg
    public bool IsMain { get; set; }
}
