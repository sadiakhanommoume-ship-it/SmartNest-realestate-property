using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SmartNest.API.Services;
using SmartNest.DataAccess;
using SmartNest.DataAccess.Data;
using SmartNest.DataAccess.Seed;
using SmartNest.Facade;
using SmartNest.Framework.Settings;

var builder = WebApplication.CreateBuilder(args);

// ---------- Settings ----------
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
builder.Services.Configure<AiSettings>(builder.Configuration.GetSection(AiSettings.SectionName));
builder.Services.Configure<ListingFeeSettings>(builder.Configuration.GetSection(ListingFeeSettings.SectionName));

// ---------- Layers ----------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDataAccess(connectionString);   // DbContext + Identity
builder.Services.AddFacades();                      // business services
builder.Services.AddSingleton<SmartNest.Facade.Interfaces.IFileStorage, LocalFileStorage>();   // saves images to wwwroot/uploads

// Allow up to 10 images x 5 MB per request
builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = 60 * 1024 * 1024);
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 60 * 1024 * 1024);

// ---------- JWT login ----------
var jwt = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()!;
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key))
        };

        // Rule: when the Admin blocks a user, the user is out from that moment.
        // Even a token that was issued earlier stops working.
        o.Events = new JwtBearerEvents
        {
            OnTokenValidated = async ctx =>
            {
                var userId = ctx.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                var db = ctx.HttpContext.RequestServices.GetRequiredService<SmartNestDbContext>();
                var blocked = userId != null && await db.Users.AnyAsync(u => u.Id == userId && u.IsBlocked);
                if (blocked) ctx.Fail("This account is blocked.");
            }
        };
    });
builder.Services.AddAuthorization();

// ---------- Controllers + Swagger ----------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SmartNest API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Paste only the JWT token (Swagger adds 'Bearer ' itself).",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ---------- Seed roles, admin, locations, property types ----------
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
        // Most common reason: the database / tables are not created yet. Run Update-Database first.
        app.Logger.LogError(ex, "Seeding failed. Did you run Add-Migration and Update-Database?");
    }
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
