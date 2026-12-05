using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartNest.Entities.Models;

namespace SmartNest.DataAccess.Data;

public class SmartNestDbContext : IdentityDbContext<ApplicationUser>
{
    public SmartNestDbContext(DbContextOptions<SmartNestDbContext> options) : base(options) { }

    public DbSet<Location> Locations => Set<Location>();
    public DbSet<PropertyType> PropertyTypes => Set<PropertyType>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<PropertyImage> PropertyImages => Set<PropertyImage>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<Inquiry> Inquiries => Set<Inquiry>();
    public DbSet<ViewHistory> ViewHistories => Set<ViewHistory>();
    public DbSet<AiUsageLog> AiUsageLogs => Set<AiUsageLog>();
    public DbSet<ListingPayment> ListingPayments => Set<ListingPayment>();

    // ---- more tables ----
    public DbSet<Division> Divisions => Set<Division>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Amenity> Amenities => Set<Amenity>();
    public DbSet<PropertyAmenity> PropertyAmenities => Set<PropertyAmenity>();
    public DbSet<PropertyDocument> PropertyDocuments => Set<PropertyDocument>();
    public DbSet<PropertyPriceHistory> PropertyPriceHistories => Set<PropertyPriceHistory>();
    public DbSet<PropertyStatusHistory> PropertyStatusHistories => Set<PropertyStatusHistory>();
    public DbSet<PropertyReport> PropertyReports => Set<PropertyReport>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<AgentProfile> AgentProfiles => Set<AgentProfile>();
    public DbSet<UserPreference> UserPreferences => Set<UserPreference>();
    public DbSet<AgentReview> AgentReviews => Set<AgentReview>();
    public DbSet<SavedSearch> SavedSearches => Set<SavedSearch>();
    public DbSet<SiteVisitRequest> SiteVisitRequests => Set<SiteVisitRequest>();
    public DbSet<InquiryReply> InquiryReplies => Set<InquiryReply>();
    public DbSet<NotificationType> NotificationTypes => Set<NotificationType>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AiSearchLog> AiSearchLogs => Set<AiSearchLog>();
    public DbSet<AiDescriptionLog> AiDescriptionLogs => Set<AiDescriptionLog>();
    public DbSet<AiRecommendation> AiRecommendations => Set<AiRecommendation>();
    public DbSet<FeePlan> FeePlans => Set<FeePlan>();
    public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
    public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);   // creates the Identity tables (AspNetUsers, AspNetRoles ...)

        b.Entity<ApplicationUser>(e =>
        {
            e.Property(x => x.FullName).HasMaxLength(100).IsRequired();
        });

        b.Entity<Location>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.City).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });

        b.Entity<PropertyType>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });

        b.Entity<Property>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Description).HasMaxLength(2000).IsRequired();
            e.Property(x => x.Price).HasPrecision(18, 2);
            e.Property(x => x.RejectionReason).HasMaxLength(500);
            e.HasIndex(x => new { x.Status, x.IsDeleted });

            e.HasOne(x => x.Agent).WithMany(u => u.Properties).HasForeignKey(x => x.AgentId);
            e.HasOne(x => x.ApprovedBy).WithMany().HasForeignKey(x => x.ApprovedById);
        });

        b.Entity<PropertyImage>(e =>
        {
            e.Property(x => x.ImageUrl).HasMaxLength(300).IsRequired();
        });

        b.Entity<Favorite>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.PropertyId }).IsUnique();   // only once
        });

        b.Entity<Inquiry>(e =>
        {
            e.Property(x => x.Message).HasMaxLength(500).IsRequired();
            e.HasIndex(x => new { x.UserId, x.PropertyId, x.CreatedAt });
        });

        b.Entity<ViewHistory>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.ViewedAt });
        });

        b.Entity<AiUsageLog>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.Feature, x.CreatedAt });
        });

        b.Entity<ListingPayment>(e =>
        {
            e.Property(x => x.Amount).HasPrecision(18, 2);
        });

        // =====================================================================
        //  Tables added later (Geography, Property extras, Admin, Profiles,
        //  Communication, AI, Billing)
        // =====================================================================

        // ---------- Geography ----------
        b.Entity<Division>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });
        b.Entity<City>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.HasIndex(x => new { x.DivisionId, x.Name }).IsUnique();
            e.HasOne(x => x.Division).WithMany(d => d.Cities).HasForeignKey(x => x.DivisionId);
        });
        b.Entity<Location>(e =>
        {
            e.HasOne(x => x.CityInfo).WithMany(c => c.Locations).HasForeignKey(x => x.CityId);
        });

        // ---------- Property extras ----------
        b.Entity<Amenity>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });
        b.Entity<PropertyAmenity>(e =>
        {
            e.HasKey(x => new { x.PropertyId, x.AmenityId });   // a property cannot have the same amenity twice
            e.HasOne(x => x.Property).WithMany().HasForeignKey(x => x.PropertyId);
            e.HasOne(x => x.Amenity).WithMany(a => a.PropertyAmenities).HasForeignKey(x => x.AmenityId);
        });
        b.Entity<PropertyDocument>(e =>
        {
            e.Property(x => x.DocumentType).HasMaxLength(100).IsRequired();
            e.Property(x => x.FileUrl).HasMaxLength(300).IsRequired();
            e.HasOne(x => x.Property).WithMany().HasForeignKey(x => x.PropertyId);
        });
        b.Entity<PropertyPriceHistory>(e =>
        {
            e.Property(x => x.OldPrice).HasPrecision(18, 2);
            e.Property(x => x.NewPrice).HasPrecision(18, 2);
            e.HasOne(x => x.Property).WithMany().HasForeignKey(x => x.PropertyId);
            e.HasOne(x => x.ChangedBy).WithMany().HasForeignKey(x => x.ChangedById);
        });
        b.Entity<PropertyStatusHistory>(e =>
        {
            e.Property(x => x.Reason).HasMaxLength(500);
            e.HasOne(x => x.Property).WithMany().HasForeignKey(x => x.PropertyId);
            e.HasOne(x => x.ChangedBy).WithMany().HasForeignKey(x => x.ChangedById);
        });
        b.Entity<PropertyReport>(e =>
        {
            e.Property(x => x.Reason).HasMaxLength(200).IsRequired();
            e.Property(x => x.Details).HasMaxLength(1000);
            e.HasIndex(x => new { x.Status, x.CreatedAt });
            e.HasOne(x => x.Property).WithMany().HasForeignKey(x => x.PropertyId);
            e.HasOne(x => x.ReportedBy).WithMany().HasForeignKey(x => x.ReportedById);
            e.HasOne(x => x.ReviewedBy).WithMany().HasForeignKey(x => x.ReviewedById);
        });

        // ---------- Administration ----------
        b.Entity<AuditLog>(e =>
        {
            e.Property(x => x.Action).HasMaxLength(100).IsRequired();
            e.Property(x => x.EntityName).HasMaxLength(100).IsRequired();
            e.Property(x => x.EntityId).HasMaxLength(100);
            e.Property(x => x.Details).HasMaxLength(1000);
            e.Property(x => x.IpAddress).HasMaxLength(64);
            e.HasIndex(x => x.CreatedAt);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        });
        b.Entity<ContactMessage>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Email).HasMaxLength(256).IsRequired();
            e.Property(x => x.Subject).HasMaxLength(200).IsRequired();
            e.Property(x => x.Message).HasMaxLength(2000).IsRequired();
        });

        // ---------- Profiles ----------
        b.Entity<AgentProfile>(e =>
        {
            e.Property(x => x.AgencyName).HasMaxLength(150);
            e.Property(x => x.LicenseNumber).HasMaxLength(100);
            e.Property(x => x.Bio).HasMaxLength(1000);
            e.Property(x => x.PhotoUrl).HasMaxLength(300);
            e.HasIndex(x => x.UserId).IsUnique();               // one profile per agent
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        });
        b.Entity<UserPreference>(e =>
        {
            e.Property(x => x.MinBudget).HasPrecision(18, 2);
            e.Property(x => x.MaxBudget).HasPrecision(18, 2);
            e.HasIndex(x => x.UserId).IsUnique();               // one preference row per user
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
            e.HasOne(x => x.PreferredLocation).WithMany().HasForeignKey(x => x.PreferredLocationId);
            e.HasOne(x => x.PreferredPropertyType).WithMany().HasForeignKey(x => x.PreferredPropertyTypeId);
        });
        b.Entity<AgentReview>(e =>
        {
            e.Property(x => x.Comment).HasMaxLength(1000);
            e.HasIndex(x => new { x.AgentId, x.ReviewerId }).IsUnique();   // one review per user per agent
            e.ToTable(t => t.HasCheckConstraint("CK_AgentReviews_Rating", "[Rating] >= 1 AND [Rating] <= 5"));
            e.HasOne(x => x.Agent).WithMany().HasForeignKey(x => x.AgentId);
            e.HasOne(x => x.Reviewer).WithMany().HasForeignKey(x => x.ReviewerId);
        });
        b.Entity<SavedSearch>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.SearchText).HasMaxLength(300);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        });
        b.Entity<SiteVisitRequest>(e =>
        {
            e.Property(x => x.Note).HasMaxLength(500);
            e.HasOne(x => x.Property).WithMany().HasForeignKey(x => x.PropertyId);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        });

        // ---------- Communication ----------
        b.Entity<InquiryReply>(e =>
        {
            e.Property(x => x.Message).HasMaxLength(500).IsRequired();
            e.HasOne(x => x.Inquiry).WithMany().HasForeignKey(x => x.InquiryId);
            e.HasOne(x => x.Sender).WithMany().HasForeignKey(x => x.SenderId);
        });
        b.Entity<NotificationType>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Description).HasMaxLength(300);
            e.HasIndex(x => x.Name).IsUnique();
        });
        b.Entity<Notification>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(150).IsRequired();
            e.Property(x => x.Message).HasMaxLength(500).IsRequired();
            e.Property(x => x.LinkUrl).HasMaxLength(300);
            e.HasIndex(x => new { x.UserId, x.IsRead });
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
            e.HasOne(x => x.NotificationType).WithMany().HasForeignKey(x => x.NotificationTypeId);
        });

        // ---------- AI ----------
        b.Entity<AiSearchLog>(e =>
        {
            e.Property(x => x.QueryText).HasMaxLength(300).IsRequired();
            e.HasIndex(x => new { x.UserId, x.CreatedAt });
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        });
        b.Entity<AiDescriptionLog>(e =>
        {
            e.Property(x => x.Keywords).HasMaxLength(300).IsRequired();
            e.Property(x => x.GeneratedText).HasMaxLength(2000).IsRequired();
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
            e.HasOne(x => x.Property).WithMany().HasForeignKey(x => x.PropertyId);
        });
        b.Entity<AiRecommendation>(e =>
        {
            e.Property(x => x.Reason).HasMaxLength(500).IsRequired();
            e.HasIndex(x => new { x.UserId, x.CreatedAt });
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
            e.HasOne(x => x.Property).WithMany().HasForeignKey(x => x.PropertyId);
        });

        // ---------- Billing ----------
        b.Entity<FeePlan>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Amount).HasPrecision(18, 2);
        });
        b.Entity<PaymentMethod>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });
        b.Entity<PaymentTransaction>(e =>
        {
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.Property(x => x.TransactionRef).HasMaxLength(100);
            e.HasIndex(x => x.TransactionRef);
            e.HasOne(x => x.ListingPayment).WithMany().HasForeignKey(x => x.ListingPaymentId);
            e.HasOne(x => x.PaymentMethod).WithMany().HasForeignKey(x => x.PaymentMethodId);
        });

        // Avoid SQL Server "multiple cascade paths" errors: all our own foreign keys = Restrict.
        // (Identity's own tables keep their default behaviour.)
        foreach (var fk in b.Model.GetEntityTypes()
                     .Where(t => t.ClrType.Namespace == "SmartNest.Entities.Models")
                     .SelectMany(t => t.GetForeignKeys()))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
