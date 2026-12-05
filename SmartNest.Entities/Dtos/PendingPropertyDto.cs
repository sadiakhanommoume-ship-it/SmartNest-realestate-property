namespace SmartNest.Entities.Dtos;

public class PendingPropertyDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
}
