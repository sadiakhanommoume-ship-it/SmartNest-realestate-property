namespace SmartNest.Framework.Settings;

public class JwtSettings
{
    public const string SectionName = "Jwt";
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "SmartNest";
    public string Audience { get; set; } = "SmartNestUsers";
    public int ExpiryMinutes { get; set; } = 120;
}
