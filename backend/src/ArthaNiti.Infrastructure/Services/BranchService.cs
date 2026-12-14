
using System.Text.RegularExpressions;
using ArthaNiti.Application.Branches.DTOs;
using ArthaNiti.Application.Branches.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ArthaNiti.Infrastructure.Services;

public class BranchService : IBranchService
{
    private readonly ArthaNitiDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<BranchService> _logger;

    public BranchService(
        ArthaNitiDbContext context,
        IWebHostEnvironment environment,
        ILogger<BranchService> logger)
    {
        _context = context;
        _environment = environment;
        _logger = logger;
    }

    // CREATE
    public async Task<BranchResponseDto> CreateAsync(
        int tenantId,
        string currentUserId,
        BranchCreateDto dto)
    {
        ValidateBranch(dto.Name, dto.CityId, dto.BranchType);

        string name = dto.Name.Trim();

        bool nameExists = await _context.Branches.AnyAsync(x =>
            x.TenantId == tenantId &&
            x.Name.ToLower() == name.ToLower() &&
            !x.IsDeleted);

        if (nameExists)
        {
            _logger.LogWarning(
                "Branch creation failed. Duplicate name: {Name}, TenantId: {TenantId}",
                name,
                tenantId);

            throw new InvalidOperationException(
                "Branch name already exists.");
        }

        string code = await GenerateBranchCodeAsync(tenantId);

        var branch = new Branch
        {
            TenantId = tenantId,
            Code = code,
            Name = name,
            CityId = dto.CityId,
            Address = dto.Address?.Trim(),
            Email = dto.Email?.Trim(),
            PhoneNumber = dto.PhoneNumber?.Trim(),
            BranchType = dto.BranchType.Trim(),
            IsActive = dto.IsActive,
            IsDeleted = false,
            CreatedAt = DateTime.Now,
            CreatedBy = currentUserId
        };

        _context.Branches.Add(branch);

        await _context.SaveChangesAsync();

        try
        {
            if (dto.Logo != null)
            {
                branch.Logo = await SaveLogoAsync(
                    dto.Logo,
                    branch.Name,
                    branch.BranchId);

                await _context.SaveChangesAsync();
            }
        }
        catch
        {
            _context.Branches.Remove(branch);
            await _context.SaveChangesAsync();
            throw;
        }

        _logger.LogInformation(
            "Branch created successfully. BranchId: {BranchId}, Code: {Code}, TenantId: {TenantId}",
            branch.BranchId,
            branch.Code,
            tenantId);

        return MapToResponse(branch);
    }

    // GET ALL
    public async Task<List<BranchResponseDto>> GetAllAsync(int tenantId)
    {
        var branches = await _context.Branches
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                !x.IsDeleted)
            .OrderBy(x => x.BranchId)
            .ToListAsync();

        return branches.Select(MapToResponse).ToList();
    }

    // GET BY ID
    public async Task<BranchResponseDto?> GetByIdAsync(
        int branchId,
        int tenantId)
    {
        var branch = await _context.Branches
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.BranchId == branchId &&
                x.TenantId == tenantId &&
                !x.IsDeleted);

        return branch == null ? null : MapToResponse(branch);
    }

    // UPDATE
    public async Task<BranchResponseDto?> UpdateAsync(
        int branchId,
        int tenantId,
        string currentUserId,
        BranchUpdateDto dto)
    {
        ValidateBranch(dto.Name, dto.CityId, dto.BranchType);

        var branch = await _context.Branches
            .FirstOrDefaultAsync(x =>
                x.BranchId == branchId &&
                x.TenantId == tenantId &&
                !x.IsDeleted);

        if (branch == null)
            return null;

        string name = dto.Name.Trim();

        bool nameExists = await _context.Branches.AnyAsync(x =>
            x.BranchId != branchId &&
            x.TenantId == tenantId &&
            x.Name.ToLower() == name.ToLower() &&
            !x.IsDeleted);

        if (nameExists)
        {
            _logger.LogWarning(
                "Branch update failed. Duplicate name: {Name}, TenantId: {TenantId}",
                name,
                tenantId);

            throw new InvalidOperationException(
                "Branch name already exists.");
        }

        string? newLogoPath = null;

        if (dto.Logo != null)
        {
            newLogoPath = await SaveLogoAsync(
                dto.Logo,
                name,
                branch.BranchId);
        }

        string? oldLogoPath = branch.Logo;

        branch.Name = name;
        branch.CityId = dto.CityId;
        branch.Address = dto.Address?.Trim();
        branch.Email = dto.Email?.Trim();
        branch.PhoneNumber = dto.PhoneNumber?.Trim();
        branch.BranchType = dto.BranchType.Trim();
        branch.IsActive = dto.IsActive;
        branch.UpdatedAt = DateTime.Now;
        branch.UpdatedBy = currentUserId;

        if (newLogoPath != null)
            branch.Logo = newLogoPath;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch
        {
            if (newLogoPath != null)
                DeleteLogo(newLogoPath);

            throw;
        }

        if (newLogoPath != null && oldLogoPath != null)
            DeleteLogo(oldLogoPath);

        _logger.LogInformation(
            "Branch updated successfully. BranchId: {BranchId}, TenantId: {TenantId}",
            branchId,
            tenantId);

        return MapToResponse(branch);
    }

    // DELETE (SOFT DELETE)
    public async Task<bool> DeleteAsync(
        int branchId,
        int tenantId,
        string currentUserId)
    {
        var branch = await _context.Branches
            .FirstOrDefaultAsync(x =>
                x.BranchId == branchId &&
                x.TenantId == tenantId &&
                !x.IsDeleted);

        if (branch == null)
            return false;

        branch.IsDeleted = true;
        branch.IsActive = false;
        branch.UpdatedAt = DateTime.Now;
        branch.UpdatedBy = currentUserId;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Branch deleted successfully. BranchId: {BranchId}, TenantId: {TenantId}",
            branchId,
            tenantId);

        return true;
    }

    // TENANT-WISE BRANCH CODE GENERATION
    private async Task<string> GenerateBranchCodeAsync(int tenantId)
    {
        var codes = await _context.Branches
            .Where(x => x.TenantId == tenantId)
            .Select(x => x.Code)
            .ToListAsync();

        int maxNumber = codes
            .Select(code =>
            {
                var match = Regex.Match(
                    code,
                    @"^BRN(\d+)$",
                    RegexOptions.IgnoreCase);

                return match.Success &&
                       int.TryParse(match.Groups[1].Value, out int number)
                    ? number
                    : 0;
            })
            .DefaultIfEmpty(0)
            .Max();

        return $"BRN{maxNumber + 1:D4}";
    }

    // LOGO SAVE
    private async Task<string> SaveLogoAsync(
        Microsoft.AspNetCore.Http.IFormFile file,
        string branchName,
        int branchId)
    {
        if (file.Length <= 0)
            throw new ArgumentException("Logo file is empty.");

        if (file.Length > 5 * 1024 * 1024)
            throw new ArgumentException("Logo size cannot exceed 5 MB.");

        string extension = Path.GetExtension(file.FileName)
            .ToLowerInvariant();

        string[] allowedExtensions =
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

        if (!allowedExtensions.Contains(extension))
            throw new ArgumentException("Invalid logo file format.");

        string folderPath = Path.Combine(
            _environment.WebRootPath ?? Path.Combine(
                _environment.ContentRootPath, "wwwroot"),
            "branch");

        Directory.CreateDirectory(folderPath);

        string safeName = Regex.Replace(
            branchName.Trim(),
            @"[^a-zA-Z0-9_-]+",
            "-").Trim('-');

        if (string.IsNullOrWhiteSpace(safeName))
            safeName = "branch";

        string fileName =
            $"{safeName}_{branchId}{extension}";

        string filePath = Path.Combine(folderPath, fileName);

        await using var stream = new FileStream(
            filePath,
            FileMode.Create,
            FileAccess.Write);

        await file.CopyToAsync(stream);

        return $"/branch/{fileName}";
    }

    // DELETE OLD LOGO
    private void DeleteLogo(string? logoPath)
    {
        if (string.IsNullOrWhiteSpace(logoPath))
            return;

        string fileName = Path.GetFileName(logoPath);

        string folderPath = Path.Combine(
            _environment.WebRootPath ?? Path.Combine(
                _environment.ContentRootPath, "wwwroot"),
            "branch");

        string filePath = Path.Combine(folderPath, fileName);

        if (File.Exists(filePath))
            File.Delete(filePath);
    }

    // VALIDATION
    private static void ValidateBranch(
        string? name,
        int cityId,
        string? branchType)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Branch name is required.");

        if (cityId <= 0)
            throw new ArgumentException("Valid CityId is required.");

        if (string.IsNullOrWhiteSpace(branchType))
            throw new ArgumentException("Branch type is required.");
    }

    // ENTITY TO RESPONSE DTO
    private static BranchResponseDto MapToResponse(Branch branch)
    {
        return new BranchResponseDto
        {
            BranchId = branch.BranchId,
            TenantId = branch.TenantId,
            Code = branch.Code,
            Name = branch.Name,
            CityId = branch.CityId,
            Address = branch.Address,
            Email = branch.Email,
            PhoneNumber = branch.PhoneNumber,
            Logo = branch.Logo,
            BranchType = branch.BranchType,
            IsActive = branch.IsActive,
            CreatedAt = branch.CreatedAt,
            CreatedBy = branch.CreatedBy,
            UpdatedAt = branch.UpdatedAt,
            UpdatedBy = branch.UpdatedBy
        };
    }
}
