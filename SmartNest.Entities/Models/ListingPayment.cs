using SmartNest.Entities.Enums;

namespace SmartNest.Entities.Models;

// Table: ListingPayments - the fee an agent pays for every property after the first (first one is free)
public class ListingPayment
{
    public int Id { get; set; }
    public string AgentId { get; set; } = string.Empty;
    public ApplicationUser Agent { get; set; } = null!;
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }
}
