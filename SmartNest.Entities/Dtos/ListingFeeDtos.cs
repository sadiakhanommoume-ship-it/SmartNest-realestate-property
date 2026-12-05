using SmartNest.Entities.Enums;

namespace SmartNest.Entities.Dtos;

// What happens after "Add property": is a fee needed, and which payment to open
public class PropertyCreateResultDto
{
    public int PropertyId { get; set; }
    public bool PaymentRequired { get; set; }
    public int? PaymentId { get; set; }
    public decimal Fee { get; set; }
}

// Shown on the Add property page: "your next property is free" or "fee is BDT 500"
public class ListingFeeInfoDto
{
    public bool NextIsFree { get; set; }
    public decimal Fee { get; set; }
}

public class AgentPaymentDto
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string PropertyTitle { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
}
