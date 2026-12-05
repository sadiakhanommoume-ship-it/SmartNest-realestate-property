using SmartNest.Entities.Enums;

namespace SmartNest.Entities.Dtos;

public class AgentPropertyItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public PropertyStatus Status { get; set; }
    public string? RejectionReason { get; set; }
    public int Inquiries { get; set; }

    // set only when the listing fee for this property is still unpaid
    public int? PaymentDueId { get; set; }
    public decimal? FeeDue { get; set; }
}
