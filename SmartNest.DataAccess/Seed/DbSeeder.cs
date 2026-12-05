using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SmartNest.DataAccess.Data;
using SmartNest.Entities.Models;
using SmartNest.Framework.Constants;

namespace SmartNest.DataAccess.Seed;

// Runs at start-up. Creates the 3 roles, the Admin account, and starter locations / property types.
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider sp, string adminEmail, string adminPassword)
    {
        var db = sp.GetRequiredService<SmartNestDbContext>();
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();

        // 1. Roles
        foreach (var role in new[] { Roles.Admin, Roles.Agent, Roles.User })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        // 2. Admin (nobody can register as Admin, so the system creates it)
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = "System Admin",
                PhoneNumber = "01700000000"
            };
            var result = await userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, Roles.Admin);
        }

        // 3. Property types
        if (!await db.PropertyTypes.AnyAsync())
        {
            db.PropertyTypes.AddRange(
                new PropertyType { Name = "Flat" },
                new PropertyType { Name = "House" },
                new PropertyType { Name = "Land" },
                new PropertyType { Name = "Commercial" });
        }

        // 4. Locations
        if (!await db.Locations.AnyAsync())
        {
            db.Locations.AddRange(
                new Location { Name = "Mirpur 2", City = "Dhaka" },
                new Location { Name = "Mirpur 10", City = "Dhaka" },
                new Location { Name = "Mirpur 12", City = "Dhaka" },
                new Location { Name = "Mirpur 14", City = "Dhaka" },
                new Location { Name = "Uttara 6", City = "Dhaka" },
                new Location { Name = "Mohakhali", City = "Dhaka" },
                new Location { Name = "Dhanmondi", City = "Dhaka" },
                new Location { Name = "Gulshan", City = "Dhaka" });
        }

        await db.SaveChangesAsync();

        await SeedExtraTablesAsync(db);
    }

    // Starter data for the lookup tables that were added later
    private static async Task SeedExtraTablesAsync(SmartNestDbContext db)
    {
        // 1. Divisions and Cities
        if (!await db.Divisions.AnyAsync())
        {
            var dhaka = new Division { Name = "Dhaka" };
            var chattogram = new Division { Name = "Chattogram" };
            var rajshahi = new Division { Name = "Rajshahi" };
            var khulna = new Division { Name = "Khulna" };
            var barishal = new Division { Name = "Barishal" };
            var sylhet = new Division { Name = "Sylhet" };
            var rangpur = new Division { Name = "Rangpur" };
            var mymensingh = new Division { Name = "Mymensingh" };

            db.Divisions.AddRange(dhaka, chattogram, rajshahi, khulna, barishal, sylhet, rangpur, mymensingh);
            db.Cities.AddRange(
                new City { Name = "Dhaka", Division = dhaka },
                new City { Name = "Gazipur", Division = dhaka },
                new City { Name = "Narayanganj", Division = dhaka },
                new City { Name = "Chattogram", Division = chattogram },
                new City { Name = "Cumilla", Division = chattogram },
                new City { Name = "Rajshahi", Division = rajshahi },
                new City { Name = "Khulna", Division = khulna },
                new City { Name = "Barishal", Division = barishal },
                new City { Name = "Sylhet", Division = sylhet },
                new City { Name = "Rangpur", Division = rangpur },
                new City { Name = "Mymensingh", Division = mymensingh });
            await db.SaveChangesAsync();
        }

        // Link the existing Locations to their City (matched by the city name already stored as text)
        var cities = await db.Cities.ToListAsync();
        var unlinked = await db.Locations.Where(l => l.CityId == null).ToListAsync();
        foreach (var loc in unlinked)
        {
            var city = cities.FirstOrDefault(c => c.Name == loc.City);
            if (city != null) loc.CityId = city.Id;
        }
        if (unlinked.Count > 0) await db.SaveChangesAsync();

        // 2. Amenities
        if (!await db.Amenities.AnyAsync())
        {
            foreach (var name in new[] { "Lift", "Parking", "Generator", "Gas supply", "Security guard", "CCTV", "Balcony", "Rooftop", "Water supply", "Internet" })
                db.Amenities.Add(new Amenity { Name = name });
        }

        // 3. Notification types
        if (!await db.NotificationTypes.AnyAsync())
        {
            db.NotificationTypes.AddRange(
                new NotificationType { Name = "PropertyApproved", Description = "Your property was approved" },
                new NotificationType { Name = "PropertyRejected", Description = "Your property was rejected" },
                new NotificationType { Name = "NewInquiry", Description = "You received a new inquiry" },
                new NotificationType { Name = "InquiryReply", Description = "An agent replied to your inquiry" },
                new NotificationType { Name = "FeeDue", Description = "A listing fee is waiting for payment" },
                new NotificationType { Name = "PaymentReceived", Description = "Your payment was received" },
                new NotificationType { Name = "VisitRequested", Description = "Someone asked to visit your property" },
                new NotificationType { Name = "VisitConfirmed", Description = "Your site visit was confirmed" });
        }

        // 4. Payment methods
        if (!await db.PaymentMethods.AnyAsync())
        {
            db.PaymentMethods.AddRange(
                new PaymentMethod { Name = "Demo payment" },
                new PaymentMethod { Name = "bKash", IsActive = false },
                new PaymentMethod { Name = "Nagad", IsActive = false },
                new PaymentMethod { Name = "Card", IsActive = false });
        }

        // 5. Fee plan (same rule as appsettings: first property free, then a fee)
        if (!await db.FeePlans.AnyAsync())
        {
            db.FeePlans.Add(new FeePlan { Name = "Standard listing fee", Amount = 500, FreeListingsPerAgent = 1 });
        }

        await db.SaveChangesAsync();
    }
}
