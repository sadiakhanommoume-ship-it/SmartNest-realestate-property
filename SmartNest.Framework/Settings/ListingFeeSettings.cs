namespace SmartNest.Framework.Settings;

// Rule from the teacher: an agent's first property is free, every later property needs a fee.
// The amount is kept in appsettings.json ("Listing:FeePerProperty") so it can be changed without touching code.
public class ListingFeeSettings
{
    public const string SectionName = "Listing";
    public decimal FeePerProperty { get; set; } = 500;   // BDT
}
