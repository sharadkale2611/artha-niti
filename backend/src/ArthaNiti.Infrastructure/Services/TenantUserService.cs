
using ArthaNiti.Application.TenantUsers.DTOs;
using ArthaNiti.Application.TenantUsers.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Identity;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace ArthaNiti.Infrastructure.Services;

public class TenantUserService : ITenantUserService
{
    private static readonly IReadOnlyDictionary<string, string> DefaultTenantRoleNames =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["ADMIN"] = "Admin",
            ["MANAGER"] = "Manager",
            ["STAFF"] = "Staff",
            ["READ_ONLY"] = "Read-only User"
        };

    private readonly ArthaNitiDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<AppRole> _roleManager;

    public TenantUserService(
        ArthaNitiDbContext context,
        UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<TenantUserProvisionResponseDto> ProvisionAsync(
        int tenantId,
        string currentUserId,
        TenantUserProvisionRequestDto dto,
        CancellationToken cancellationToken)
    {
        var email = dto.Email.Trim();
        var fullName = dto.FullName.Trim();

        if (await _userManager.FindByEmailAsync(email) is not null)
            throw new InvalidOperationException("Email is already registered.");

        var defaultIdentityRole =
            Environment.GetEnvironmentVariable("DEFAULT_USER_ROLE") ?? "User";
        var identityRole =
            await _roleManager.FindByNameAsync(defaultIdentityRole);

        if (identityRole is null || identityRole.TenantId != tenantId)
            throw new InvalidOperationException(
                $"The configured identity role '{defaultIdentityRole}' is unavailable for this tenant.");

        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        TenantRole? tenantRole;
        var roleCode = dto.TenantRoleCode?.Trim();

        if (!string.IsNullOrWhiteSpace(roleCode))
        {
            if (!DefaultTenantRoleNames.TryGetValue(roleCode, out var roleName))
            {
                throw new InvalidOperationException(
                    "The selected default role is not supported.");
            }

            tenantRole = await _context.TenantRoles
                .FirstOrDefaultAsync(role =>
                    role.TenantId == tenantId &&
                    role.Code == roleCode,
                    cancellationToken);

            if (tenantRole is null)
            {
                tenantRole = new TenantRole
                {
                    TenantId = tenantId,
                    Code = roleCode.ToUpperInvariant(),
                    Name = roleName,
                    Description = "Default role created during user provisioning.",
                    IsSystemRole = false,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = currentUserId
                };

                _context.TenantRoles.Add(tenantRole);
                await _context.SaveChangesAsync(cancellationToken);
            }
            else if (tenantRole.IsActive != true || tenantRole.IsDeleted != false)
            {
                throw new InvalidOperationException(
                    "The selected default role is inactive for this tenant.");
            }
        }
        else if (dto.TenantRoleId is int tenantRoleId)
        {
            tenantRole = await _context.TenantRoles
                .FirstOrDefaultAsync(role =>
                    role.TenantRoleId == tenantRoleId &&
                    role.TenantId == tenantId &&
                    role.IsActive == true &&
                    role.IsDeleted == false,
                    cancellationToken);

            if (tenantRole is null)
            {
                throw new InvalidOperationException(
                    "The selected role does not exist or is inactive for this tenant.");
            }
        }
        else
        {
            throw new InvalidOperationException(
                "A valid default role code or tenant role ID is required.");
        }

        var temporaryPassword = GenerateTemporaryPassword();
        var isActive = string.Equals(
            dto.Status,
            "active",
            StringComparison.OrdinalIgnoreCase);

        var appUser = new AppUser
        {
            FullName = fullName,
            UserName = email,
            Email = email,
            TenantId = tenantId,
            EmailConfirmed = false
        };

        var createResult = await _userManager.CreateAsync(
            appUser,
            temporaryPassword);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(
                ", ",
                createResult.Errors.Select(error => error.Description));
            throw new InvalidOperationException(errors);
        }

        var roleResult = await _userManager.AddToRoleAsync(
            appUser,
            defaultIdentityRole);

        if (!roleResult.Succeeded)
        {
            var errors = string.Join(
                ", ",
                roleResult.Errors.Select(error => error.Description));
            throw new InvalidOperationException(errors);
        }

        var now = DateTime.Now;
        var tenantUser = new TenantUser
        {
            TenantId = tenantId,
            UserId = appUser.Id,
            IsPrimary = false,
            Status = isActive ? 1 : 0,
            JoinedAt = now,
            IsActive = isActive,
            IsDeleted = false,
            CreatedAt = now,
            CreatedBy = currentUserId
        };

        _context.Set<TenantUser>().Add(tenantUser);
        await _context.SaveChangesAsync(cancellationToken);

        _context.Set<TenantUserRole>().Add(new TenantUserRole
        {
            TenantId = tenantId,
            TenantUserId = tenantUser.TenantUserId,
            TenantRoleId = tenantRole.TenantRoleId,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = now,
            CreatedBy = currentUserId
        });

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new TenantUserProvisionResponseDto
        {
            User = MapToDto(tenantUser),
            TemporaryPassword = temporaryPassword
        };
    }

    // CREATE
    public async Task<TenantUserResponseDto> CreateAsync(
        int tenantId,
        string currentUserId,
        TenantUserCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.UserId))
            throw new InvalidOperationException("User ID is required.");

        var appUser = await _userManager.FindByIdAsync(dto.UserId);
        if (appUser is null || appUser.TenantId != tenantId)
            throw new InvalidOperationException(
                "User was not found in this tenant.");

        bool exists = await _context.Set<TenantUser>()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.UserId == dto.UserId);

        if (exists)
            throw new InvalidOperationException(
                "User already exists in this tenant.");

        var entity = new TenantUser
        {
            TenantId = tenantId,
            UserId = dto.UserId,
            IsPrimary = dto.IsPrimary,
            Status = dto.Status,
            JoinedAt = DateTime.Now,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.Now,
            CreatedBy = currentUserId
        };

        _context.Set<TenantUser>().Add(entity);

        await _context.SaveChangesAsync();

        return MapToDto(entity);
    }

    // GET ALL
    public async Task<List<TenantUserResponseDto>> GetAllAsync(
        int tenantId)
    {
        var users = await _context.Set<TenantUser>()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                !x.IsDeleted)
            .OrderByDescending(x => x.TenantUserId)
            .ToListAsync();

        return users.Select(MapToDto).ToList();
    }

    // GET BY ID
    public async Task<TenantUserResponseDto?> GetByIdAsync(
        int tenantId,
        int tenantUserId)
    {
        var user = await _context.Set<TenantUser>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.TenantUserId == tenantUserId &&
                !x.IsDeleted);

        return user == null ? null : MapToDto(user);
    }

    // UPDATE
    public async Task<TenantUserResponseDto?> UpdateAsync(
        int tenantId,
        int tenantUserId,
        string currentUserId,
        TenantUserUpdateDto dto)
    {
        var user = await _context.Set<TenantUser>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.TenantUserId == tenantUserId &&
                !x.IsDeleted);

        if (user == null)
            return null;

        user.IsPrimary = dto.IsPrimary;
        user.Status = dto.Status;
        user.IsActive = dto.IsActive;
        user.UpdatedAt = DateTime.Now;
        user.UpdatedBy = currentUserId;

        await _context.SaveChangesAsync();

        return MapToDto(user);
    }

    // SOFT DELETE
    public async Task<bool> DeleteAsync(
        int tenantId,
        int tenantUserId,
        string currentUserId)
    {
        var user = await _context.Set<TenantUser>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.TenantUserId == tenantUserId &&
                !x.IsDeleted);

        if (user == null)
            return false;

        user.IsDeleted = true;
        user.IsActive = false;
        user.UpdatedAt = DateTime.Now;
        user.UpdatedBy = currentUserId;

        await _context.SaveChangesAsync();

        return true;
    }

    // ENTITY TO DTO MAPPING
    private static TenantUserResponseDto MapToDto(
        TenantUser user)
    {
        return new TenantUserResponseDto
        {
            TenantUserId = user.TenantUserId,
            TenantId = user.TenantId,
            UserId = user.UserId,
            IsPrimary = user.IsPrimary,
            Status = user.Status,
            JoinedAt = user.JoinedAt,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            CreatedBy = user.CreatedBy,
            UpdatedAt = user.UpdatedAt,
            UpdatedBy = user.UpdatedBy
        };
    }

    private static string GenerateTemporaryPassword()
    {
        const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string lower = "abcdefghijkmnopqrstuvwxyz";
        const string digits = "23456789";
        const string symbols = "!@#$%&*";
        const string all = upper + lower + digits + symbols;

        var password = new char[20];
        password[0] = upper[RandomNumberGenerator.GetInt32(upper.Length)];
        password[1] = lower[RandomNumberGenerator.GetInt32(lower.Length)];
        password[2] = digits[RandomNumberGenerator.GetInt32(digits.Length)];
        password[3] = symbols[RandomNumberGenerator.GetInt32(symbols.Length)];

        for (var index = 4; index < password.Length; index++)
            password[index] = all[RandomNumberGenerator.GetInt32(all.Length)];

        for (var index = password.Length - 1; index > 0; index--)
        {
            var swapIndex = RandomNumberGenerator.GetInt32(index + 1);
            (password[index], password[swapIndex]) =
                (password[swapIndex], password[index]);
        }

        return new string(password);
    }
}
