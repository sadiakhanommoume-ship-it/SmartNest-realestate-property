namespace SmartNest.Framework.Constants;

// All business-rule numbers from the requirement analysis in one place
public static class AppConstants
{
    public const int PageSize = 10;
    public const int MaxImagesPerProperty = 10;
    public const int MaxImageSizeMb = 5;
    public const int MaxPendingPerAgent = 20;
    public const int MaxInquiriesPerPropertyPerDay = 3;
    public const int InquiryMinLength = 10;
    public const int InquiryMaxLength = 500;
    public const int AiSearchMaxLength = 300;
    public const int AiSearchPerHour = 20;
    public const int AiDescriptionPerHour = 10;
    public const int FreeListingsPerAgent = 1;       // the first property of an agent is free
}
