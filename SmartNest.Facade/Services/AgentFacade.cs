using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SmartNest.DataAccess.Data;
using SmartNest.Entities.Dtos;
using SmartNest.Entities.Enums;
using SmartNest.Entities.Models;
using SmartNest.Facade.Interfaces;
using SmartNest.Framework.Constants;
using SmartNest.Framework.Helpers;
using SmartNest.Framework.Settings;

namespace SmartNest.Facade.Services;

public class AgentFacade : IAgentFacade
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

    private readonly SmartNestDbContext _db;
    private readonly IFileStorage _storage;

    private readonly ListingFeeSettings _fee;

    private readonly IHistoryFacade _history;
    private readonly INotificationFacade _notifications;

    public AgentFacade(SmartNestDbContext db, IFileStorage storage, IOptions<ListingFeeSettings> fee,
                       IHistoryFacade history, INotificationFacade notifications)
    {
        _db = db;
        _storage = storage;
        _fee = fee.Value;
        _history = history;
        _notifications = notifications;
    }

    // ---------------- Add ----------------
    public async Task<ServiceResult<PropertyCreateResultDto>> CreatePropertyAsync(string agentId, PropertyCreateDto dto, List<ImageFileDto> images)
    {
        var error = await ValidateDtoAsync(dto);
        if (error != null) return ServiceResult<PropertyCreateResultDto>.Fail(error);

        // Image rules: at least 1, at most 10, JPG/PNG only, max 5 MB each
        if (images.Count == 0)
            return ServiceResult<PropertyCreateResultDto>.Fail("Every property needs at least 1 image.");
        if (images.Count > AppConstants.MaxImagesPerProperty)
            return ServiceResult<PropertyCreateResultDto>.Fail($"You can upload at most {AppConstants.MaxImagesPerProperty} images.");
        var fileError = ValidateFiles(images);
        if (fileError != null) return ServiceResult<PropertyCreateResultDto>.Fail(fileError);

        // Rule: an agent can have at most 20 Pending properties
        if (await PendingCountAsync(agentId) >= AppConstants.MaxPendingPerAgent)
            return ServiceResult<PropertyCreateResultDto>.Fail($"You already have {AppConstants.MaxPendingPerAgent} properties waiting for approval.");

        // Rule (teacher): the FIRST property of an agent is free, every property after that needs a fee.
        // Soft-deleted properties are counted too, so deleting and re-adding does not give another free listing.
        var feeRequired = _fee.FeePerProperty > 0 && await _db.Properties.AnyAsync(p => p.AgentId == agentId);

        var property = new Property
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            Price = dto.Price,
            Bedrooms = dto.Bedrooms,
            Bathrooms = dto.Bathrooms,
            AreaSqft = dto.AreaSqft,
            ListingType = dto.ListingType,
            LocationId = dto.LocationId,
            PropertyTypeId = dto.PropertyTypeId,
            AgentId = agentId,
            Status = PropertyStatus.Pending      // becomes public only after Admin approves it
        };

        for (var i = 0; i < images.Count; i++)
        {
            var ext = Path.GetExtension(images[i].FileName).ToLowerInvariant();
            var url = await _storage.SaveAsync(images[i].Content, ext);
            property.Images.Add(new PropertyImage { ImageUrl = url, IsMain = i == 0 });
        }
        // the amenities the agent ticked (only active ones that really exist)
        foreach (var amenityId in await ValidAmenityIdsAsync(dto.AmenityIds))
            _db.PropertyAmenities.Add(new PropertyAmenity { Property = property, AmenityId = amenityId });

        ListingPayment? payment = null;
        if (feeRequired)
        {
            // The Admin cannot approve this property until the fee is Paid
            payment = new ListingPayment
            {
                AgentId = agentId,
                Property = property,
                Amount = _fee.FeePerProperty,
                Status = PaymentStatus.Pending
            };
            _db.ListingPayments.Add(payment);
        }

        _db.Properties.Add(property);
        await _db.SaveChangesAsync();

        await _history.LogStatusChangeAsync(property.Id, PropertyStatus.Pending, PropertyStatus.Pending, agentId, "Property submitted");
        if (feeRequired)
            await _notifications.NotifyAsync(agentId, "FeeDue", "Listing fee due",
                $"Please pay BDT {_fee.FeePerProperty:N0} for \"{property.Title}\" so the Admin can review it.",
                $"/Agent/Payments/Pay/{payment!.Id}");

        var result = new PropertyCreateResultDto
        {
            PropertyId = property.Id,
            PaymentRequired = feeRequired,
            PaymentId = payment?.Id,
            Fee = payment?.Amount ?? 0
        };

        var message = feeRequired
            ? $"Property saved. Please pay the listing fee of BDT {_fee.FeePerProperty:N0} so the Admin can review it."
            : "Property submitted. Your first listing is free. It will be visible after the Admin approves it.";
        return ServiceResult<PropertyCreateResultDto>.Ok(result, message);
    }

    // ---------------- My list ----------------
    public async Task<ServiceResult<List<AgentPropertyItemDto>>> GetMyPropertiesAsync(string agentId)
    {
        var list = await _db.Properties.AsNoTracking()
            .Where(p => p.AgentId == agentId && !p.IsDeleted)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new AgentPropertyItemDto
            {
                Id = p.Id,
                Title = p.Title,
                Location = p.Location.Name,
                Price = p.Price,
                Status = p.Status,
                RejectionReason = p.RejectionReason,
                Inquiries = p.Inquiries.Count(),
                PaymentDueId = _db.ListingPayments
                    .Where(x => x.PropertyId == p.Id && x.Status != PaymentStatus.Paid)
                    .Select(x => (int?)x.Id).FirstOrDefault(),
                FeeDue = _db.ListingPayments
                    .Where(x => x.PropertyId == p.Id && x.Status != PaymentStatus.Paid)
                    .Select(x => (decimal?)x.Amount).FirstOrDefault()
            })
            .ToListAsync();

        return ServiceResult<List<AgentPropertyItemDto>>.Ok(list);
    }

    // ---------------- Edit ----------------
    public async Task<ServiceResult<bool>> UpdatePropertyAsync(string agentId, int propertyId, PropertyCreateDto dto)
    {
        // "x.AgentId == agentId" makes sure an agent can edit only his/her own property
        var p = await _db.Properties.FirstOrDefaultAsync(x => x.Id == propertyId && x.AgentId == agentId && !x.IsDeleted);
        if (p is null) return ServiceResult<bool>.Fail("Property not found.");

        var error = await ValidateDtoAsync(dto);
        if (error != null) return ServiceResult<bool>.Fail(error);

        var oldPrice = p.Price;
        var oldStatus = p.Status;
        var importantChanged = p.Price != dto.Price || p.LocationId != dto.LocationId || p.PropertyTypeId != dto.PropertyTypeId;
        var backToPending = (p.Status == PropertyStatus.Approved && importantChanged)   // approved + important change
                            || p.Status == PropertyStatus.Rejected;                     // rejected + fixed = submit again

        if (backToPending && await PendingCountAsync(agentId) >= AppConstants.MaxPendingPerAgent)
            return ServiceResult<bool>.Fail($"You already have {AppConstants.MaxPendingPerAgent} properties waiting for approval.");

        p.Title = dto.Title.Trim();
        p.Description = dto.Description.Trim();
        p.Price = dto.Price;
        p.Bedrooms = dto.Bedrooms;
        p.Bathrooms = dto.Bathrooms;
        p.AreaSqft = dto.AreaSqft;
        p.ListingType = dto.ListingType;
        p.LocationId = dto.LocationId;
        p.PropertyTypeId = dto.PropertyTypeId;
        p.UpdatedAt = DateTime.UtcNow;

        if (backToPending)
        {
            p.Status = PropertyStatus.Pending;
            p.RejectionReason = null;
            p.ApprovedById = null;
            p.ApprovedAt = null;
        }

        await _db.SaveChangesAsync();

        if (oldPrice != dto.Price)
            await _history.LogPriceChangeAsync(p.Id, oldPrice, dto.Price, agentId);
        // amenities: replace the old selection with the new one
        var wantedAmenities = await ValidAmenityIdsAsync(dto.AmenityIds);
        var oldAmenities = await _db.PropertyAmenities.Where(x => x.PropertyId == p.Id).ToListAsync();
        _db.PropertyAmenities.RemoveRange(oldAmenities.Where(x => !wantedAmenities.Contains(x.AmenityId)));
        foreach (var amenityId in wantedAmenities.Where(a => oldAmenities.All(x => x.AmenityId != a)))
            _db.PropertyAmenities.Add(new PropertyAmenity { PropertyId = p.Id, AmenityId = amenityId });
        if (backToPending)
            await _history.LogStatusChangeAsync(p.Id, oldStatus, PropertyStatus.Pending, agentId, "Edited by the agent, sent for approval again");

        return ServiceResult<bool>.Ok(true, backToPending
            ? "Property updated and sent for approval again."
            : "Property updated.");
    }

    // ---------------- Delete (soft) ----------------
    public async Task<ServiceResult<bool>> DeletePropertyAsync(string agentId, int propertyId)
    {
        var p = await _db.Properties.FirstOrDefaultAsync(x => x.Id == propertyId && x.AgentId == agentId && !x.IsDeleted);
        if (p is null) return ServiceResult<bool>.Fail("Property not found.");

        p.IsDeleted = true;        // the row stays in the database, only hidden
        p.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true, "Property deleted.");
    }

    // ---------------- Dashboard ----------------
    public async Task<ServiceResult<AgentDashboardDto>> GetDashboardAsync(string agentId)
    {
        var mine = _db.Properties.AsNoTracking().Where(p => p.AgentId == agentId && !p.IsDeleted);

        var dto = new AgentDashboardDto
        {
            TotalProperties = await mine.CountAsync(),
            PendingApproval = await mine.CountAsync(p => p.Status == PropertyStatus.Pending),
            Inquiries = await _db.Inquiries.CountAsync(i => i.Property.AgentId == agentId && !i.Property.IsDeleted),
            TotalViews = await mine.SumAsync(p => p.ViewCount)
        };
        return ServiceResult<AgentDashboardDto>.Ok(dto);
    }

    // ---------------- Get By Id (for the Edit page) ----------------
    public async Task<ServiceResult<AgentPropertyEditDto>> GetMyPropertyAsync(string agentId, int propertyId)
    {
        var dto = await _db.Properties.AsNoTracking()
            .Where(p => p.Id == propertyId && p.AgentId == agentId && !p.IsDeleted)
            .Select(p => new AgentPropertyEditDto
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                Price = p.Price,
                Bedrooms = p.Bedrooms,
                Bathrooms = p.Bathrooms,
                AreaSqft = p.AreaSqft,
                ListingType = p.ListingType,
                LocationId = p.LocationId,
                PropertyTypeId = p.PropertyTypeId,
                Status = p.Status,
                RejectionReason = p.RejectionReason,
                AmenityIds = _db.PropertyAmenities.Where(a => a.PropertyId == p.Id).Select(a => a.AmenityId).ToList(),
                Images = p.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.Id)
                    .Select(i => new PropertyImageDto { Id = i.Id, Url = i.ImageUrl, IsMain = i.IsMain })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        return dto is null
            ? ServiceResult<AgentPropertyEditDto>.Fail("Property not found.")
            : ServiceResult<AgentPropertyEditDto>.Ok(dto);
    }

    // ---------------- Add more images to an existing property ----------------
    public async Task<ServiceResult<bool>> AddImagesAsync(string agentId, int propertyId, List<ImageFileDto> images)
    {
        var p = await _db.Properties.Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == propertyId && x.AgentId == agentId && !x.IsDeleted);
        if (p is null) return ServiceResult<bool>.Fail("Property not found.");

        if (images.Count == 0) return ServiceResult<bool>.Fail("Please choose at least one image.");
        if (p.Images.Count + images.Count > AppConstants.MaxImagesPerProperty)
            return ServiceResult<bool>.Fail($"A property can have at most {AppConstants.MaxImagesPerProperty} images (it already has {p.Images.Count}).");

        var fileError = ValidateFiles(images);
        if (fileError != null) return ServiceResult<bool>.Fail(fileError);

        foreach (var img in images)
        {
            var ext = Path.GetExtension(img.FileName).ToLowerInvariant();
            var url = await _storage.SaveAsync(img.Content, ext);
            p.Images.Add(new PropertyImage { ImageUrl = url, IsMain = !p.Images.Any(i => i.IsMain) });
        }

        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true, "Images added.");
    }

    // ---------------- Delete one image ----------------
    public async Task<ServiceResult<bool>> DeleteImageAsync(string agentId, int propertyId, int imageId)
    {
        var p = await _db.Properties.Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == propertyId && x.AgentId == agentId && !x.IsDeleted);
        if (p is null) return ServiceResult<bool>.Fail("Property not found.");

        var img = p.Images.FirstOrDefault(i => i.Id == imageId);
        if (img is null) return ServiceResult<bool>.Fail("Image not found.");

        // Rule: every property needs at least 1 image
        if (p.Images.Count <= 1) return ServiceResult<bool>.Fail("A property needs at least 1 image, so the last one cannot be deleted.");

        var url = img.ImageUrl;
        var wasMain = img.IsMain;
        _db.PropertyImages.Remove(img);
        if (wasMain)
        {
            var next = p.Images.Where(i => i.Id != imageId).OrderBy(i => i.Id).First();
            next.IsMain = true;
        }

        await _db.SaveChangesAsync();
        await _storage.DeleteAsync(url);
        return ServiceResult<bool>.Ok(true, "Image deleted.");
    }

    // ---------------- Listing fee ----------------
    public async Task<ServiceResult<ListingFeeInfoDto>> GetListingFeeInfoAsync(string agentId)
    {
        var hasAny = await _db.Properties.AnyAsync(p => p.AgentId == agentId);
        return ServiceResult<ListingFeeInfoDto>.Ok(new ListingFeeInfoDto
        {
            NextIsFree = !hasAny || _fee.FeePerProperty <= 0,
            Fee = _fee.FeePerProperty
        });
    }

    public async Task<ServiceResult<List<AgentPaymentDto>>> GetMyPaymentsAsync(string agentId)
    {
        var list = await _db.ListingPayments.AsNoTracking()
            .Where(x => x.AgentId == agentId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new AgentPaymentDto
            {
                Id = x.Id,
                PropertyId = x.PropertyId,
                PropertyTitle = x.Property.Title,
                Amount = x.Amount,
                Status = x.Status,
                CreatedAt = x.CreatedAt,
                PaidAt = x.PaidAt
            }).ToListAsync();
        return ServiceResult<List<AgentPaymentDto>>.Ok(list);
    }

    public async Task<ServiceResult<AgentPaymentDto>> GetPaymentAsync(string agentId, int paymentId)
    {
        var dto = await _db.ListingPayments.AsNoTracking()
            .Where(x => x.Id == paymentId && x.AgentId == agentId)   // only the agent's own payment
            .Select(x => new AgentPaymentDto
            {
                Id = x.Id,
                PropertyId = x.PropertyId,
                PropertyTitle = x.Property.Title,
                Amount = x.Amount,
                Status = x.Status,
                CreatedAt = x.CreatedAt,
                PaidAt = x.PaidAt
            }).FirstOrDefaultAsync();

        return dto is null
            ? ServiceResult<AgentPaymentDto>.Fail("Payment not found.")
            : ServiceResult<AgentPaymentDto>.Ok(dto);
    }

    // DEMO payment: it only marks the fee as Paid. A real gateway (bKash / SSLCommerz)
    // can be connected here later without changing the rest of the project.
    public async Task<ServiceResult<bool>> PayAsync(string agentId, int paymentId)
    {
        var pay = await _db.ListingPayments.Include(x => x.Property)
            .FirstOrDefaultAsync(x => x.Id == paymentId && x.AgentId == agentId);
        if (pay is null) return ServiceResult<bool>.Fail("Payment not found.");
        if (pay.Status == PaymentStatus.Paid) return ServiceResult<bool>.Fail("This fee is already paid.");
        if (pay.Property.IsDeleted) return ServiceResult<bool>.Fail("This property was deleted, so there is nothing to pay.");

        pay.Status = PaymentStatus.Paid;
        pay.PaidAt = DateTime.UtcNow;

        // keep a record of the payment attempt (demo method)
        var method = await _db.PaymentMethods.FirstOrDefaultAsync(m => m.Name == "Demo payment");
        if (method is null)
        {
            method = new PaymentMethod { Name = "Demo payment" };
            _db.PaymentMethods.Add(method);
        }
        _db.PaymentTransactions.Add(new PaymentTransaction
        {
            ListingPaymentId = pay.Id,
            PaymentMethod = method,
            TransactionRef = "DEMO-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(),
            Amount = pay.Amount,
            Status = PaymentStatus.Paid
        });

        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true, "Payment received. Your property is now waiting for the Admin's approval.");
    }

    // ---------------- helpers ----------------
    // keeps only the amenity ids that exist and are active
    private async Task<List<int>> ValidAmenityIdsAsync(List<int>? ids)
    {
        if (ids is null || ids.Count == 0) return new List<int>();
        var wanted = ids.Distinct().ToList();
        return await _db.Amenities.Where(a => a.IsActive && wanted.Contains(a.Id)).Select(a => a.Id).ToListAsync();
    }
    // JPG/PNG only, max 5 MB each
    private static string? ValidateFiles(List<ImageFileDto> images)
    {
        foreach (var img in images)
        {
            var ext = Path.GetExtension(img.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                return $"'{img.FileName}': only JPG and PNG files are allowed.";
            if (img.Length > AppConstants.MaxImageSizeMb * 1024L * 1024L)
                return $"'{img.FileName}' is bigger than {AppConstants.MaxImageSizeMb} MB.";
        }
        return null;
    }

    private Task<int> PendingCountAsync(string agentId) =>
        _db.Properties.CountAsync(p => p.AgentId == agentId && !p.IsDeleted && p.Status == PropertyStatus.Pending);

    private async Task<string?> ValidateDtoAsync(PropertyCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title)) return "Title is required.";
        if (string.IsNullOrWhiteSpace(dto.Description)) return "Description is required.";
        if (dto.Price <= 0) return "Price must be greater than zero.";
        if (!Enum.IsDefined(dto.ListingType)) return "Listing type must be Rent or Sale.";
        // Location and property type must come from the list made by the Admin
        if (!await _db.Locations.AnyAsync(l => l.Id == dto.LocationId)) return "Selected location does not exist.";
        if (!await _db.PropertyTypes.AnyAsync(t => t.Id == dto.PropertyTypeId)) return "Selected property type does not exist.";
        return null;
    }
}
