
using ArthaNiti.Infrastructure.Identity;
using ArthaNiti.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ArthaNiti.Infrastructure.Persistence.Seeder;

public static class DatabaseSeeder
{
    private static readonly (string Code, string Name)[] DefaultTenantRoles =
    [
        ("ADMIN", "Admin"),
        ("MANAGER", "Manager"),
        ("STAFF", "Staff"),
        ("READ_ONLY", "Read-only User")
    ];

    public static async Task SeedAsync(
        ArthaNitiDbContext context,
        UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager,
        bool seedDefaultTenantRoles = false)
    {
        // --------------------------------------------
        // Read roles from .env
        // --------------------------------------------

        var rolesValue =
            Environment.GetEnvironmentVariable("IDENTITY_ROLES");

        var roles = (rolesValue ?? "User")
            .Split(
                ',',
                StringSplitOptions.RemoveEmptyEntries)
            .Select(role => role.Trim())
            .Where(role => !string.IsNullOrWhiteSpace(role))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        // --------------------------------------------
        // Create missing roles
        // --------------------------------------------

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new AppRole
                    {
                        Name = role,
                        TenantId = 1
                    });

                if (!result.Succeeded)
                {
                    var errors = string.Join(
                        ", ",
                        result.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"Failed to create role '{role}': {errors}");
                }
            }
        }

        if (seedDefaultTenantRoles)
        {
            await SeedDefaultTenantRolesAsync(context);
        }

        // --------------------------------------------
        // Initial Super Admin
        // --------------------------------------------

        var adminEmail =
            Environment.GetEnvironmentVariable("ADMIN_EMAIL")
            ?? "admin@arthaniti.com";

        var existingAdmin =
            await userManager.FindByEmailAsync(adminEmail);

        if (existingAdmin == null)
        {
            // --------------------------------------------
            // Create initial Super Admin user
            // --------------------------------------------

            var adminPassword =
                Environment.GetEnvironmentVariable("ADMIN_PASSWORD")
                ?? "Admin@123";

            var adminUser = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "ArthaNiti Super Admin",
                TenantId = 1,
                EmailConfirmed = true
            };

            var userResult = await userManager.CreateAsync(
                adminUser,
                adminPassword);

            if (!userResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    userResult.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Failed to create initial Super Admin user: {errors}");
            }

            // --------------------------------------------
            // Assign Super Admin role
            // --------------------------------------------

            if (roles.Contains(
                "SuperAdmin",
                StringComparer.OrdinalIgnoreCase))
            {
                var roleResult = await userManager.AddToRoleAsync(
                    adminUser,
                    "SuperAdmin");

                if (!roleResult.Succeeded)
                {
                    var errors = string.Join(
                        ", ",
                        roleResult.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"Failed to assign Super Admin role: {errors}");
                }
            }
        }
    }

    private static async Task SeedDefaultTenantRolesAsync(
        ArthaNitiDbContext context)
    {
        var tenantIds = await context.Tenants
            .AsNoTracking()
            .Where(tenant => tenant.IsActive == true && tenant.IsDeleted == false)
            .Select(tenant => tenant.TenantId)
            .ToListAsync();

        if (tenantIds.Count == 0)
        {
            return;
        }

        var existingRoles = await context.TenantRoles
            .AsNoTracking()
            .Where(role => tenantIds.Contains(role.TenantId))
            .Select(role => new { role.TenantId, role.Code })
            .ToListAsync();

        var roleCodesByTenant = existingRoles
            .GroupBy(role => role.TenantId)
            .ToDictionary(
                group => group.Key,
                group => new HashSet<string>(
                    group.Select(role => role.Code),
                    StringComparer.OrdinalIgnoreCase));

        var rolesToAdd = new List<TenantRole>();

        foreach (var tenantId in tenantIds)
        {
            if (!roleCodesByTenant.TryGetValue(tenantId, out var existingCodes))
            {
                existingCodes = new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);
                roleCodesByTenant.Add(tenantId, existingCodes);
            }

            foreach (var defaultRole in DefaultTenantRoles)
            {
                if (!existingCodes.Add(defaultRole.Code))
                {
                    continue;
                }

                rolesToAdd.Add(new TenantRole
                {
                    TenantId = tenantId,
                    Code = defaultRole.Code,
                    Name = defaultRole.Name,
                    Description = "Development/testing role; configure permissions before production use.",
                    IsSystemRole = false,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        if (rolesToAdd.Count > 0)
        {
            context.TenantRoles.AddRange(rolesToAdd);
            await context.SaveChangesAsync();
        }
    }
}
