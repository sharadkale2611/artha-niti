using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Domain.Enums;
using ArthaNiti.Infrastructure.Identity;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace ArthaNiti.Infrastructure.Services;

public class TenantService : ITenantService
{
    private readonly ArthaNitiDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserManager<AppUser> _userManager;
    public TenantService(ArthaNitiDbContext context, IWebHostEnvironment environment, IHttpContextAccessor httpContextAccessor, UserManager<AppUser> userManager)
    {
        _context = context;
        _environment = environment;
        _httpContextAccessor = httpContextAccessor;
        _userManager = userManager;
    }

    public async Task<List<TenantResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var tenants = await _context.Tenants
            .AsNoTracking()
            .OrderBy(t => t.TenantId)
            .ToListAsync(cancellationToken);

        return tenants.Select(MapToResponse).ToList();
    }

    public async Task<TenantResponseDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var tenant = await _context.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TenantId == id, cancellationToken);

        return tenant is null ? null : MapToResponse(tenant);
    }

    public async Task<TenantResponseDto> CreateAsync(
        TenantCreateDto dto,
        CancellationToken cancellationToken = default)
    {
        var tenant = new Tenant
        {
            TenantCode = dto.TenantCode,
            TenantName = dto.TenantName,
            DisplayName = dto.DisplayName,
            BusinessType = dto.BusinessType,
            Slug = dto.Slug,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Logo = dto.Logo,
            Status = dto.Status,
            IsActive = dto.IsActive,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tenants.Add(tenant);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToResponse(tenant);
    }

    public async Task<bool> UpdateAsync(
        int id,
        TenantUpdateDto dto,
        CancellationToken cancellationToken = default)
    {
        var tenant = await _context.Tenants
            .FirstOrDefaultAsync(t => t.TenantId == id, cancellationToken);

        if (tenant is null)
            return false;

        tenant.TenantCode = dto.TenantCode;
        tenant.TenantName = dto.TenantName; 
        tenant.DisplayName = dto.DisplayName?.Trim() ?? tenant.DisplayName;
        tenant.BusinessType = dto.BusinessType?.Trim() ?? tenant.BusinessType;
        tenant.Slug = dto.Slug;
        tenant.Email = dto.Email;
        tenant.PhoneNumber = dto.PhoneNumber;
        tenant.Logo = dto.Logo ?? tenant.Logo;
        tenant.Status = (int?)dto.Status ?? tenant.Status;
        tenant.IsActive = (bool?)dto.IsActive ?? tenant.IsActive;
        tenant.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
    private void DeleteOldLogo(string? oldLogo)
    {
        if (string.IsNullOrWhiteSpace(oldLogo))
            return;

        var webRoot = _environment.WebRootPath
            ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

        var uploadsRoot = Path.GetFullPath(
            Path.Combine(webRoot, "uploads", "tenants"));

        var relativePath = oldLogo.TrimStart('/').Replace(
            '/', Path.DirectorySeparatorChar);

        var fullPath = Path.GetFullPath(
            Path.Combine(webRoot, relativePath));

        if (!fullPath.StartsWith(
            uploadsRoot + Path.DirectorySeparatorChar,
            StringComparison.OrdinalIgnoreCase))
            return;

        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    public async Task<TenantResponseDto?> UploadLogoAsync(
    int id,
    IFormFile logo,
    CancellationToken cancellationToken = default)
    {
        var tenant = await _context.Tenants
            .FirstOrDefaultAsync(
               t => t.TenantId == id && t.IsDeleted == false,
                cancellationToken);

        if (tenant == null)
            return null;

        if (logo == null || logo.Length == 0)
            throw new ArgumentException("Please select a logo.");

        // Maximum file size: 5 MB
        if (logo.Length > 5 * 1024 * 1024)
            throw new ArgumentException("Logo size cannot exceed 5 MB.");

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

        var extension = Path.GetExtension(logo.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
            throw new ArgumentException(
                "Only JPG, JPEG, PNG and WEBP files are allowed.");

        var allowedContentTypes = new[]
        {
        "image/jpeg",
        "image/png",
        "image/webp"
    };

        if (!allowedContentTypes.Contains(logo.ContentType.ToLowerInvariant()))
            throw new ArgumentException("Invalid image content type.");

        // Tenant name folder
        var folderName = string.Join("_",
            tenant.TenantName.Split(Path.GetInvalidFileNameChars()));

        folderName = folderName.Trim().Trim('.');

        if (string.IsNullOrWhiteSpace(folderName))
            folderName = $"Tenant_{id}";

        var relativeFolder = Path.Combine(
            "uploads",
            "tenants",
            folderName);

        var uploadFolder = Path.Combine(
            _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"),
            relativeFolder);

        Directory.CreateDirectory(uploadFolder);

        // Unique logo file name
        var fileName = $"{Guid.NewGuid():N}{extension}";

        var filePath = Path.Combine(uploadFolder, fileName);

        // Relative path for database
        var logoPath = "/" + Path.Combine(
            relativeFolder,
            fileName).Replace("\\", "/");

        // Save new logo
        await using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await logo.CopyToAsync(stream, cancellationToken);
        }

        var oldLogo = tenant.Logo;

        try
        {
            tenant.Logo = logoPath;
            tenant.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            if (File.Exists(filePath))
                File.Delete(filePath);

            throw;
        }

        // Delete previous logo after successful database update
        DeleteOldLogo(oldLogo);

        return MapToResponse(tenant);
    }

    public async Task<bool> DeleteAsync(
    int id,
    CancellationToken cancellationToken = default)
    {
        var updatedRows = await _context.Tenants
            .Where(t => t.TenantId == id && t.IsDeleted == false)
            .ExecuteUpdateAsync(set => set
                .SetProperty(t => t.IsDeleted, true)
                .SetProperty(t => t.IsActive, false)
                .SetProperty(t => t.UpdatedAt, DateTime.UtcNow),
                cancellationToken);

        return updatedRows > 0;
    }

    private static TenantResponseDto MapToResponse(Tenant tenant)
    {
        return new TenantResponseDto
        {
            TenantId = tenant.TenantId,
            TenantCode = tenant.TenantCode,
            TenantName = tenant.TenantName,
            DisplayName = tenant.DisplayName,
            BusinessType = tenant.BusinessType,
            Slug = tenant.Slug,
            Email = tenant.Email,
            PhoneNumber = tenant.PhoneNumber,
            Logo = tenant.Logo,
            Status = RequiredValue(tenant.Status, nameof(Tenant.Status), tenant.TenantId),
            IsActive = RequiredValue(tenant.IsActive, nameof(Tenant.IsActive), tenant.TenantId),
            IsDeleted = RequiredValue(tenant.IsDeleted, nameof(Tenant.IsDeleted), tenant.TenantId),
            CreatedAt = RequiredValue(tenant.CreatedAt, nameof(Tenant.CreatedAt), tenant.TenantId),
            CreatedBy = tenant.CreatedBy,
            UpdatedAt = tenant.UpdatedAt,
            UpdatedBy = tenant.UpdatedBy
        };
    }

    private static T RequiredValue<T>(T? value, string field, int tenantId)
        where T : struct
    {
        return value ?? throw new InvalidOperationException(
            $"TenantId {tenantId} has NULL in required field {field}.");
    }

    // ================= ORGANIZATION PROFILE =================

    private string GetCurrentUserId()
    {
        var user = _httpContextAccessor.HttpContext?.User;

        if (user?.Identity?.IsAuthenticated != true)
            throw new UnauthorizedAccessException("User is not authenticated.");

        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? user.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException("User ID not found.");

        return userId;
    }

    private async Task<int> GetCurrentTenantIdAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var tenantUser = await _context.TenantUsers
            .AsNoTracking()
            .Where(x =>
                x.UserId == userId &&
                x.IsActive &&
                !x.IsDeleted)
            .OrderByDescending(x => x.IsPrimary)
            .FirstOrDefaultAsync(cancellationToken);

        if (tenantUser == null)
            throw new InvalidOperationException(
                "No active organization is linked with this user.");

        return tenantUser.TenantId;
    }

    private static string GenerateSlug(string tenantName)
    {
        var slug = tenantName.Trim().ToLowerInvariant();

        slug = Regex.Replace(slug, @"[^a-z0-9]+", "-");
        slug = slug.Trim('-');

        return slug;
    }

    private async Task<OrganizationProfileResponseDto?> MapOrganizationProfileAsync(
        int tenantId,
        CancellationToken cancellationToken)
    {
        var tenant = await _context.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId && x.IsDeleted == false,
                cancellationToken);

        if (tenant == null)
            return null;

        var contact = await _context.TenantContacts
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.IsActive &&
                !x.IsDeleted)
            .OrderByDescending(x => x.TenantContactId)
            .FirstOrDefaultAsync(cancellationToken);

        var domain = await _context.TenantDomains
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.IsActive &&
                !x.IsDeleted)
            .OrderByDescending(x => x.IsPrimary)
            .FirstOrDefaultAsync(cancellationToken);

        var subscription = await (
            from s in _context.TenantSubscriptions.AsNoTracking()
            join p in _context.SubscriptionPlans.AsNoTracking()
                on s.SubscriptionPlanId equals p.SubscriptionPlanId
            where s.TenantId == tenantId
                  && s.IsActive
                  && !s.IsDeleted
                  && s.IsCurrent
            orderby s.TenantSubscriptionId descending
            select new
            {
                PlanName = p.Name,
                s.BillingCycle,
                s.SubscriptionAmount,
                s.CurrencyCode,
                s.StartDate,
                s.EndDate,
                s.NextBillingDate,
                s.Status
            })
            .FirstOrDefaultAsync(cancellationToken);
        //    var user = await _userManager.Users
        //.FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);
        // Get primary user linked with this tenant
        var tenantUser = await _context.TenantUsers
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.IsPrimary &&
                x.IsActive &&
                !x.IsDeleted)
            .FirstOrDefaultAsync(cancellationToken);

        AppUser? identityUser = null;

        if (tenantUser != null)
        {
            identityUser = await _userManager.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.Id == tenantUser.UserId,
                    cancellationToken);
        }

        return new OrganizationProfileResponseDto
        {
            // Organization
            TenantId = tenant.TenantId,
            TenantCode = tenant.TenantCode,
            TenantName = tenant.TenantName,
            DisplayName = tenant.DisplayName,
            BusinessType = tenant.BusinessType,
            Slug = tenant.Slug,
            Email = identityUser?.Email,
            PhoneNumber = identityUser?.PhoneNumber,
            Logo = tenant.Logo,

            // Contact
            ContactPersonName = contact?.ContactPersonName,
            ContactEmail = contact?.Email,
            ContactPhoneNumber = contact?.PhoneNumber,
            Address = contact?.Address,
            City = contact?.City,
            State = contact?.State,
            PinCode = contact?.PinCode,
            GSTIN = contact?.GSTIN,
            PAN = contact?.PAN,

            // Domain
            DomainName = domain?.DomainName,
            DomainType = domain?.DomainType.ToString(),
            IsDomainVerified = domain?.IsVerified ?? false,
            IsPrimaryDomain = domain?.IsPrimary ?? false,

            // Subscription
            SubscriptionPlanName = subscription?.PlanName,
            BillingCycle = subscription?.BillingCycle.ToString(),
            SubscriptionAmount = subscription?.SubscriptionAmount,
            CurrencyCode = subscription?.CurrencyCode,
            SubscriptionStartDate = subscription?.StartDate,
            SubscriptionEndDate = subscription?.EndDate,
            NextBillingDate = subscription?.NextBillingDate,
            SubscriptionStatus = subscription?.Status.ToString(),

            // Status
            IsActive = tenant.IsActive ?? false,
            CreatedAt = tenant.CreatedAt
        };
    }

    // GET MY ORGANIZATION
    public async Task<OrganizationProfileResponseDto?> GetMyOrganizationAsync(
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        var tenantId = await GetCurrentTenantIdAsync(
            userId, cancellationToken);

        return await MapOrganizationProfileAsync(
            tenantId, cancellationToken);
    }

    // CREATE MY ORGANIZATION
    public async Task<OrganizationProfileResponseDto> CreateMyOrganizationAsync(
        OrganizationProfileCreateDto dto,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        // User should not already have an active organization.
        var existingTenant = await _context.TenantUsers
            .AnyAsync(x =>
                x.UserId == userId &&
                x.IsActive &&
                !x.IsDeleted,
                cancellationToken);

        if (existingTenant)
            throw new InvalidOperationException(
                "This user is already linked with an active organization.");

        if (string.IsNullOrWhiteSpace(dto.TenantName))
            throw new ArgumentException("Organization name is required.");

        var slug = GenerateSlug(dto.TenantName);

        if (string.IsNullOrWhiteSpace(slug))
            throw new ArgumentException("Invalid organization name.");

        var duplicateSlug = await _context.Tenants
            .AnyAsync(x =>
                x.Slug == slug &&
                x.IsDeleted == false,
                cancellationToken);

        if (duplicateSlug)
            slug = $"{slug}-{Guid.NewGuid().ToString("N")[..6]}";

        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var tenant = new Tenant
            {
                TenantCode = $"TEN-{Guid.NewGuid():N}"[..12].ToUpperInvariant(),
                TenantName = dto.TenantName.Trim(),
                DisplayName = dto.DisplayName?.Trim(),
                BusinessType = dto.BusinessType?.Trim(),
                Slug = slug,
                Email = dto.Email?.Trim(),
                PhoneNumber = dto.PhoneNumber?.Trim(),
                Status = 1,
                IsActive = true,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            };

            _context.Tenants.Add(tenant);
            await _context.SaveChangesAsync(cancellationToken);

            // Link current user with the newly created organization.
            var tenantUser = new TenantUser
            {
                TenantId = tenant.TenantId,
                UserId = userId,
                IsPrimary = true,
                Status = 1,
                JoinedAt = DateTime.UtcNow,
                IsActive = true,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            };

            _context.TenantUsers.Add(tenantUser);

            // Create contact only when contact details are supplied.
            if (!string.IsNullOrWhiteSpace(dto.ContactPersonName) ||
                !string.IsNullOrWhiteSpace(dto.ContactEmail) ||
                !string.IsNullOrWhiteSpace(dto.ContactPhoneNumber) ||
                !string.IsNullOrWhiteSpace(dto.City))
            {
                var contact = new TenantContact
                {
                    TenantId = tenant.TenantId,
                    ContactPersonName = dto.ContactPersonName?.Trim() ?? string.Empty,
                    Email = dto.ContactEmail?.Trim() ?? string.Empty,
                    PhoneNumber = dto.ContactPhoneNumber?.Trim() ?? string.Empty,
                    Address = dto.Address?.Trim(),
                    City = dto.City?.Trim() ?? string.Empty,
                    State = dto.State?.Trim(),
                    PinCode = dto.PinCode?.Trim(),
                    GSTIN = dto.GSTIN?.Trim(),
                    PAN = dto.PAN?.Trim(),
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                _context.TenantContacts.Add(contact);
            }

            // Create domain only when supplied.
            if (!string.IsNullOrWhiteSpace(dto.DomainName))
            {
                var domain = new TenantDomain
                {
                    TenantId = tenant.TenantId,
                    DomainName = dto.DomainName.Trim(),
                    DomainType = DomainType.Subdomain,
                    IsPrimary = true,
                    IsVerified = false,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                _context.TenantDomains.Add(domain);
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return (await MapOrganizationProfileAsync(
                tenant.TenantId, cancellationToken))!;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    // UPDATE MY ORGANIZATION
    public async Task<OrganizationProfileResponseDto?> UpdateMyOrganizationAsync(
        OrganizationProfileUpdateDto dto,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        var tenantId = await GetCurrentTenantIdAsync(
            userId, cancellationToken);

        var tenant = await _context.Tenants
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId && x.IsDeleted == false,
                cancellationToken);

        if (tenant == null)
            return null;

        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            tenant.TenantName = dto.TenantName.Trim();
            tenant.DisplayName = dto.DisplayName?.Trim();
            tenant.BusinessType = dto.BusinessType?.Trim();
            tenant.Email = dto.Email?.Trim();
            tenant.PhoneNumber = dto.PhoneNumber?.Trim();
            tenant.UpdatedAt = DateTime.UtcNow;
            tenant.UpdatedBy = userId;

            var contact = await _context.TenantContacts
                .FirstOrDefaultAsync(x =>
                    x.TenantId == tenantId &&
                    x.IsActive &&
                    !x.IsDeleted,
                    cancellationToken);

            if (contact == null)
            {
                contact = new TenantContact
                {
                    TenantId = tenantId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId,
                    IsActive = true,
                    IsDeleted = false
                };

                _context.TenantContacts.Add(contact);
            }

            contact.ContactPersonName =
                dto.ContactPersonName?.Trim() ?? string.Empty;
            contact.Email = dto.ContactEmail?.Trim() ?? string.Empty;
            contact.PhoneNumber = dto.ContactPhoneNumber?.Trim() ?? string.Empty;
            contact.Address = dto.Address?.Trim();
            contact.City = dto.City?.Trim() ?? string.Empty;
            contact.State = dto.State?.Trim();
            contact.PinCode = dto.PinCode?.Trim();
            contact.GSTIN = dto.GSTIN?.Trim();
            contact.PAN = dto.PAN?.Trim();
            contact.UpdatedAt = DateTime.UtcNow;
            contact.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return await MapOrganizationProfileAsync(
                tenantId, cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}