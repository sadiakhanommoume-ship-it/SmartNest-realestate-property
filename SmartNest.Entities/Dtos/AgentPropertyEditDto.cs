using SmartNest.Entities.Enums;

namespace SmartNest.Entities.Dtos;

public class PropertyImageDto
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public bool IsMain { get; set; }
}

// Everything the Edit page needs: the form fields (from PropertyCreateDto) + status + current images
public class AgentPropertyEditDto : PropertyCreateDto
{
    public int Id { get; set; }
    public PropertyStatus Status { get; set; }
    public string? RejectionReason { get; set; }
    public List<PropertyImageDto> Images { get; set; } = new();
}
