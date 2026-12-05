using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartNest.DataAccess;
using SmartNest.DataAccess.Data;
using SmartNest.DataAccess.Seed;
using SmartNest.Facade;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Settings;
using SmartNest.Web.UI.Services;

var builder = WebApplication.CreateBuilder(args);

// Every POST form must carry an anti-forgery token (security)
builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

// Allow up to 10 images x 5 MB per request
builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = 60 * 1024 * 1024);
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 60 * 1024 * 1024);

// ---------- Layers (same as CRM: Web.UI -> Facade -> DataAccess) ----------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName)); // only the API uses JWT
builder.Services.Configure<ListingFeeSettings>(builder.Configuration.GetSection(ListingFeeSettings.SectionName));
builder.Services.AddDataAccess(connectionString);   // DbContext + Identity
builder.Services.AddFacades();                      // business services
builder.Services.AddSingleton<IFileStorage, LocalFileStorage>();   // saves images to wwwroot/uploads

// ---------- Login (cookie) ----------
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Account/Login";
        o.AccessDeniedPath = "/Account/AccessDenied";
        o.ExpireTimeSpan = TimeSpan.FromHours(2);
        o.SlidingExpiration = true;

        // Rule: when the Admin blocks a user, the user is out from that moment
        o.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = async ctx =>
            {
                var userId = ctx.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                var db = ctx.HttpContext.RequestServices.GetRequiredService<SmartNestDbContext>();
                if (userId != null && await db.Users.AnyAsync(u => u.Id == userId && u.IsBlocked))
                {
                    ctx.RejectPrincipal();
                    await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                }
            }
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// ---------- Seed: roles, default Admin, locations, property types ----------
using (var scope = app.Services.CreateScope())
{
    try
    {
        var cfg = app.Configuration;
        await DbSeeder.SeedAsync(scope.ServiceProvider,
            cfg["Seed:AdminEmail"] ?? "admin@smartnest.com",
            cfg["Seed:AdminPassword"] ?? "Admin@12345");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Seeding failed. Did you run Update-Database?");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Admin area first, then the normal website routes
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
