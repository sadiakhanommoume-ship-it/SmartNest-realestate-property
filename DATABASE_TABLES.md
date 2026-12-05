# SmartNestDb2 - 41 tables

## A. Core (9)
| Table | Purpose |
|---|---|
| Properties | Every property (status Pending/Approved/Rejected, soft delete, who approved) |
| PropertyImages | Images of a property (max 10) |
| Locations | Areas managed by Admin (Mirpur 10 ...), optional link to Cities |
| PropertyTypes | Flat, House, Land, Commercial |
| Favorites | Properties saved by a User |
| Inquiries | Messages sent to an Agent |
| ViewHistories | Properties a User opened |
| AiUsageLogs | Counts AI calls per hour (rate limit) |
| ListingPayments | Listing fee of an Agent (first property free) |

## B. Added later (24)
| Group | Tables |
|---|---|
| Geography | Divisions, Cities |
| Property extras | Amenities, PropertyAmenities, PropertyDocuments, PropertyPriceHistories, PropertyStatusHistories, PropertyReports |
| Administration | AuditLogs, ContactMessages |
| Profiles | AgentProfiles, UserPreferences, AgentReviews, SavedSearches, SiteVisitRequests |
| Communication | InquiryReplies, NotificationTypes, Notifications |
| AI | AiSearchLogs, AiDescriptionLogs, AiRecommendations |
| Billing | FeePlans, PaymentMethods, PaymentTransactions |

## C. ASP.NET Identity (7)
AspNetUsers, AspNetRoles, AspNetUserRoles, AspNetUserClaims, AspNetRoleClaims, AspNetUserLogins, AspNetUserTokens

## D. EF Core (1)
__EFMigrationsHistory

Total = 9 + 24 + 7 + 1 = 41
