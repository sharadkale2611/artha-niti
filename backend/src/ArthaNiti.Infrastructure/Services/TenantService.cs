using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace ArthaNiti.Infrastructure.Services;

public class TenantService : ITenantService
{
    private readonly ArthaNitiDbContext _context;
    private readonly IWebHostEnvironment _environment;
    public TenantService(ArthaNitiDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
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
}