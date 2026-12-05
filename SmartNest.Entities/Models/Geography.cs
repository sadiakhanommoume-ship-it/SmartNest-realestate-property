namespace SmartNest.Entities.Models;

// Table: Divisions (Dhaka, Chattogram, Rajshahi ...)
public class Division
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;   // unique
    public ICollection<City> Cities { get; set; } = new List<City>();
}

// Table: Cities (a city / district inside a Division)
public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DivisionId { get; set; }
    public Division Division { get; set; } = null!;
    public ICollection<Location> Locations { get; set; } = new List<Location>();
}
