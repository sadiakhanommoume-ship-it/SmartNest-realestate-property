using SmartNest.Entities.Enums;

namespace SmartNest.Entities.Models;

// Table: FeePlans (the listing-fee rule: amount + how many listings are free)
public class FeePlan
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int FreeListingsPerAgent { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// Table: PaymentMethods (Demo, bKash, Nagad, Card ...)
public class PaymentMethod
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;   // unique
    public bool IsActive { get; set; } = true;
}

// Table: PaymentTransactions (one row per payment attempt of a listing fee)
public class PaymentTransaction
{
    public int Id { get; set; }
    public int ListingPaymentId { get; set; }
    public ListingPayment ListingPayment { get; set; } = null!;
    public int PaymentMethodId { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = null!;
    public string? TransactionRef { get; set; }      // id from the payment gateway
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
