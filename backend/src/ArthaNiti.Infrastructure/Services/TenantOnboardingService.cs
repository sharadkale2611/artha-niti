using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Application.TenantUserRoles.DTOs;
using ArthaNiti.Application.TenantUserRoles.Interfaces;
using ArthaNiti.Application.TenantUsers.DTOs;
using ArthaNiti.Application.TenantUsers.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Domain.Enums;
using ArthaNiti.Infrastructure.Identity;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace ArthaNiti.Infrastructure.Services
{
    public class TenantOnboardingService : ITenantOnboardingService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly ITenantService _tenantService;
        private readonly ITenantContactService _contactService;
        private readonly ITenantDomainService _domainService;
        private readonly ISubscriptionPlanService _subscriptionService;
        private readonly ITenantModuleService _moduleService;

        private readonly ITenantSubscriptionService
            _tenantSubscriptionService;

        private readonly IHttpContextAccessor _httpContextAccessor;

        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly ITenantUserService _tenantUserService;
        private readonly ITenantUserRoleService _tenantUserRoleService;

        public TenantOnboardingService(
        ArthaNitiDbContext context,
        ITenantService tenantService,
        ITenantContactService contactService,
        ITenantDomainService domainService,
        ISubscriptionPlanService subscriptionService,
        ITenantModuleService moduleService,
        ITenantSubscriptionService tenantSubscriptionService,
        IHttpContextAccessor httpContextAccessor,
        UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager,
        ITenantUserService tenantUserService,
        ITenantUserRoleService tenantUserRoleService)
        {
            _context = context;
            _tenantService = tenantService;
            _contactService = contactService;
            _domainService = domainService;
            _subscriptionService = subscriptionService;
            _moduleService = moduleService;
            _tenantSubscriptionService = tenantSubscriptionService;
            _httpContextAccessor = httpContextAccessor;

            _userManager = userManager;
            _roleManager = roleManager;
            _tenantUserService = tenantUserService;
            _tenantUserRoleService = tenantUserRoleService;
        }

        public async Task<int> CreateAsync(
            TenantOnboardingCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            var organization = dto.Organization;

            var subdomain = organization.Subdomain?
                .Trim()
                .ToLowerInvariant();

            var now = DateTime.Now;

            var user = _httpContextAccessor.HttpContext?.User;

            var createdBy =
                user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user?.FindFirst("sub")?.Value;

            // ================================================
            // 1. VALIDATE SUBSCRIPTION PLAN
            // ================================================

            var plan = await _subscriptionService
                .GetByIdAsync(dto.PlanId);

            if (plan is null || !plan.IsActive)
            {
                throw new ValidationException(
                    "Please select an active subscription plan.");
            }

            // ================================================
            // 2. GET SUBSCRIPTION PLAN PRICE
            // ================================================

            var planPrice = await _context.SubscriptionPlanPrices
                .AsNoTracking()
                .Where(x =>
                    x.SubscriptionPlanId == dto.PlanId &&
                    x.BillingCycle == BillingCycle.Monthly &&
                    x.CurrencyCode == "INR" &&
                    x.IsActive &&
                    !x.IsDeleted &&
                    x.EffectiveFrom <= now &&
                    (x.EffectiveTo == null ||
                     x.EffectiveTo > now))
                .OrderByDescending(x => x.EffectiveFrom)
                .ThenByDescending(x => x.SubscriptionPlanPriceId)
                .FirstOrDefaultAsync(cancellationToken);

            if (planPrice is null)
            {
                throw new ValidationException(
                    "No active monthly price is available " +
                    "for the selected subscription plan.");
            }

            // ================================================
            // 3. VALIDATE SUBDOMAIN
            // ================================================

            if (string.IsNullOrEmpty(subdomain) ||
                !Regex.IsMatch(
                    subdomain,
                    @"\A[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?\z"))
            {
                throw new ValidationException(
                    "Enter a valid subdomain, " +
                    "for example 'btdservices'.");
            }

            // ================================================
            // 4. VALIDATE MODULES
            // ================================================

            if (dto.ModuleNames is null)
            {
                throw new ValidationException(
                    "ModuleNames must be an array.");
            }

            var moduleNames = dto.ModuleNames
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            // ================================================
            // BEGIN TRANSACTION
            // ================================================

            await using var transaction =
                await _context.Database
                    .BeginTransactionAsync(cancellationToken);

            // ================================================
            // 5. CREATE TENANT
            // ================================================

            var tenant = await _tenantService.CreateAsync(
                new TenantCreateDto
                {
                    TenantCode = organization.TenantCode.Trim(),
                    TenantName = organization.TenantName.Trim(),

                    DisplayName = organization.DisplayName?.Trim(),
                    BusinessType = organization.BusinessType?.Trim(),

                    Slug = subdomain,
                    // Contact Email and PhoneNumber
                    Email = dto.Contact.Email?.Trim().ToLowerInvariant(),
                    PhoneNumber = dto.Contact.PhoneNumber?.Trim(),
                    Status = 1,
                    IsActive = true
                },
                cancellationToken);

            var tenantId = tenant.TenantId;
            // CREATE DEFAULT STAFF ROLE

            await EnsureDefaultStaffRoleAsync(
                tenantId,
                createdBy ?? throw new UnauthorizedAccessException(
                    "Authenticated user ID is missing."),
                cancellationToken);

            // ================================================
            // 6. CREATE TENANT DOMAIN
            // ================================================

            await _domainService.CreateForTenantAsync(
                tenantId,
                new TenantDomainCreateDto
                {
                    DomainName = $"{subdomain}.arthaniti.in",
                    DomainType = DomainType.Subdomain,
                    IsPrimary = true,
                    IsActive = true
                },
                cancellationToken);

            // ================================================
            // 7. CREATE TENANT CONTACT
            // ================================================

            await _contactService.CreateAsync(
                tenantId,
                dto.Contact,
                cancellationToken);

            // ================================================
            // 8. ADMINISTRATOR ASSIGNMENT
            // ================================================

            await SaveAdministratorAsync(
                tenantId,
                dto.Administrator,
                createdBy ?? throw new UnauthorizedAccessException(
                    "Authenticated user ID is missing."),
                cancellationToken);
            // ================================================
            // 9. CREATE TENANT SUBSCRIPTION
            // ================================================
            var isFreePlan =
            plan.IsFree &&
            planPrice.SellingPrice == 0 &&
            planPrice.SetupFee == 0;

            var hasTrial = plan.TrialDays > 0;

            var subscriptionStatus = hasTrial
                ? TenantSubscriptionStatus.Trial
                : isFreePlan
                    ? TenantSubscriptionStatus.Active
                    : TenantSubscriptionStatus.PendingPayment;

            DateTime? trialEndDate = hasTrial
                ? now.AddDays(plan.TrialDays)
                : null;

            DateTime? currentPeriodEnd = hasTrial
                ? trialEndDate
                : isFreePlan
                    ? now.AddMonths(1)
                    : null;

            await _tenantSubscriptionService.CreateAsync(
                new TenantSubscriptionCreateDto
                {
                    TenantId = tenantId,

                    SubscriptionPlanId =
                        plan.SubscriptionPlanId,

                    SubscriptionPlanPriceId =
                        planPrice.SubscriptionPlanPriceId,

                    BillingCycle = planPrice.BillingCycle,

                    CurrencyCode = planPrice.CurrencyCode,

                    SubscriptionAmount = planPrice.SellingPrice,

                    SetupFee = planPrice.SetupFee,

                    TaxPercentage = planPrice.TaxPercentage,

                    IsTaxInclusive = planPrice.IsTaxInclusive,

                    StartDate = now,

                    CurrentPeriodStart =
                        isFreePlan || hasTrial ? now : null,

                    CurrentPeriodEnd = currentPeriodEnd,

                    TrialStartDate = hasTrial ? now : null,

                    TrialEndDate = trialEndDate,

                    NextBillingDate = trialEndDate,

                    AutoRenew = false,

                    CancelAtPeriodEnd = false,

                    IsCurrent = true,

                    Status = subscriptionStatus,

                    IsActive = true
                },
                createdBy);

            // ================================================
            // 10. CREATE TENANT MODULES
            // ================================================

            foreach (var moduleName in moduleNames)
            {
                await _moduleService.CreateForTenantAsync(
                    tenantId,
                    new TenantModuleCreateDto
                    {
                        ModuleName = moduleName,
                        IsActive = true
                    },
                    cancellationToken);
            }

            // ================================================
            // COMMIT TRANSACTION
            // ================================================

            await transaction.CommitAsync(cancellationToken);

            return tenantId;
        }

        public async Task<List<TenantOnboardingResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var tenants = await _context.Tenants
        .AsNoTracking()
        .Where(x => x.IsDeleted == false)
        .OrderByDescending(x => x.TenantId)
        .ToListAsync(cancellationToken);

            var result = new List<TenantOnboardingResponseDto>();

            foreach (var tenant in tenants)
            {
                var response = await MapToOnboardingResponseAsync(
                    tenant,
                    cancellationToken);

                result.Add(response);
            }

            return result;

        }

        public async Task<TenantOnboardingResponseDto?> GetByIdAsync(int tenantId, CancellationToken cancellationToken = default)
        {
            var tenant = await _context.Tenants
        .AsNoTracking()
        .FirstOrDefaultAsync(
            x => x.TenantId == tenantId &&
                 x.IsDeleted == false,
            cancellationToken);

            if (tenant is null)
                return null;

            return await MapToOnboardingResponseAsync(
                tenant,
                cancellationToken);
        }

        public async Task<bool> UpdateAsync(int tenantId, TenantOnboardingUpdateDto dto, CancellationToken cancellationToken = default)
        {
            var organization = dto.Organization;

            var subdomain = organization.Subdomain?
                .Trim()
                .ToLowerInvariant();

            var tenantCode = organization.TenantCode.Trim();

            var now = DateTime.UtcNow;

            // ==========================================
            // AUTHENTICATED USER
            // ==========================================

            var user = _httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true ||
                !user.IsInRole("SuperAdmin"))
            {
                throw new UnauthorizedAccessException(
                    "SuperAdmin access is required.");
            }

            var updatedBy =
                user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user.FindFirst("sub")?.Value
                ?? throw new UnauthorizedAccessException(
                    "Authenticated user ID is missing.");

            // ==========================================
            // VALIDATE SUBDOMAIN
            // ==========================================

            if (string.IsNullOrWhiteSpace(subdomain) ||
                !Regex.IsMatch(
                    subdomain,
                    @"\A[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?\z"))
            {
                throw new ValidationException(
                    "Please enter a valid subdomain.");
            }

            if (dto.ModuleNames is null)
            {
                throw new ValidationException(
                    "ModuleNames must be an array.");
            }

            if (dto.ModuleNames.Any(x =>
                string.IsNullOrWhiteSpace(x) ||
                x.Trim().Length > 100))
            {
                throw new ValidationException(
                    "Module names must contain between 1 and 100 characters.");
            }

            var moduleNames = dto.ModuleNames
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            var domainName = $"{subdomain}.arthaniti.in";

            // ==========================================
            // BEGIN TRANSACTION
            // ==========================================

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable,
                    cancellationToken);

            // ==========================================
            // GET TENANT
            // ==========================================

            var tenant = await _context.Tenants
                .FirstOrDefaultAsync(
                    x => x.TenantId == tenantId &&
                         x.IsDeleted == false,
                    cancellationToken);

            if (tenant is null)
                return false;

            // ==========================================
            // CHECK DUPLICATE TENANT CODE
            // ==========================================

            var duplicateCode = await _context.Tenants
                .IgnoreQueryFilters()
                .AnyAsync(
                    x => x.TenantId != tenantId &&
                         x.TenantCode == tenantCode,
                    cancellationToken);

            if (duplicateCode)
            {
                throw new ValidationException(
                    "Tenant code already exists.");
            }

            // ==========================================
            // CHECK DUPLICATE SUBDOMAIN
            // ==========================================

            var duplicateSlug = await _context.Tenants
                .IgnoreQueryFilters()
                .AnyAsync(
                    x => x.TenantId != tenantId &&
                         x.Slug == subdomain,
                    cancellationToken);

            if (duplicateSlug)
            {
                throw new ValidationException(
                    "Subdomain already exists.");
            }

            // ==========================================
            // GET TENANT CONTACT
            // ==========================================

            var contact = await _context.TenantContacts
                .FirstOrDefaultAsync(
                    x => x.TenantContactId == dto.TenantContactId &&
                         x.TenantId == tenantId &&
                         !x.IsDeleted,
                    cancellationToken);

            if (contact is null)
            {
                throw new ValidationException(
                    "Tenant contact not found.");
            }

            // ==========================================
            // GET PRIMARY SUBDOMAIN
            // ==========================================

            var domain = await _context.TenantDomains
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.DomainType == DomainType.Subdomain &&
                    !x.IsDeleted)
                .OrderByDescending(x => x.IsPrimary)
                .ThenBy(x => x.TenantDomainId)
                .FirstOrDefaultAsync(cancellationToken);

            var domainId = domain?.TenantDomainId ?? 0;

            var duplicateDomain = await _context.TenantDomains
                .AnyAsync(
                    x => x.TenantDomainId != domainId &&
                         x.DomainName == domainName,
                    cancellationToken);

            if (duplicateDomain)
            {
                throw new ValidationException(
                    "Domain name already exists.");
            }

            // ==========================================
            // 1. UPDATE ORGANIZATION
            // ==========================================

            tenant.TenantCode = tenantCode;
            tenant.TenantName = organization.TenantName.Trim();

            tenant.DisplayName =
                organization.DisplayName?.Trim();

            tenant.BusinessType =
                organization.BusinessType?.Trim();

            tenant.Slug = subdomain;
            // Update Email and PhoneNumber
            tenant.Email = dto.Contact.Email?.Trim().ToLowerInvariant();
            tenant.PhoneNumber = dto.Contact.PhoneNumber?.Trim();

            tenant.UpdatedAt = now;
            tenant.UpdatedBy = updatedBy;

            // ==========================================
            // 2. UPDATE CONTACT
            // ==========================================

            contact.ContactPersonName =
                dto.Contact.ContactPersonName.Trim();

            contact.Email =
                dto.Contact.Email.Trim();

            contact.PhoneNumber =
                dto.Contact.PhoneNumber.Trim();

            contact.GSTIN =
                dto.Contact.GSTIN?.Trim();

            contact.PAN =
                dto.Contact.PAN?.Trim();

            contact.City =
                dto.Contact.City.Trim();

            contact.State =
                dto.Contact.State?.Trim();

            contact.PinCode =
                dto.Contact.PinCode?.Trim();

            contact.Address =
                dto.Contact.Address?.Trim();

            contact.UpdatedAt = now;
            contact.UpdatedBy = updatedBy;

            // ==========================================
            // 3. UPDATE DOMAIN
            // ==========================================

            if (domain is null)
            {
                var hasPrimaryDomain =
                    await _context.TenantDomains.AnyAsync(
                        x => x.TenantId == tenantId &&
                             x.IsPrimary &&
                             !x.IsDeleted,
                        cancellationToken);

                await _domainService.CreateForTenantAsync(
                    tenantId,
                    new TenantDomainCreateDto
                    {
                        DomainName = domainName,
                        DomainType = DomainType.Subdomain,
                        IsPrimary = !hasPrimaryDomain,
                        IsActive = true
                    },
                    cancellationToken);
            }
            else if (!string.Equals(
                domain.DomainName,
                domainName,
                StringComparison.OrdinalIgnoreCase))
            {
                domain.DomainName = domainName;

                // Reset verification when domain changes
                domain.IsVerified = false;
                domain.VerificationToken = null;
                domain.VerifiedAt = null;

                domain.UpdatedAt = now;
                domain.UpdatedBy = updatedBy;
            }

            // ==========================================
            // 4. GET EXISTING MODULES
            // ==========================================

            var existingModules = await _context.TenantModules
                .Where(x => x.TenantId == tenantId)
                .ToListAsync(cancellationToken);

            var selectedModules = new HashSet<string>(
                moduleNames,
                StringComparer.OrdinalIgnoreCase);

            // ==========================================
            // REMOVE UNSELECTED MODULES
            // ==========================================

            foreach (var module in existingModules)
            {
                if (!module.IsDeleted &&
                    !selectedModules.Contains(module.ModuleName))
                {
                    module.IsDeleted = true;
                    module.IsActive = false;

                    module.UpdatedAt = now;
                    module.UpdatedBy = updatedBy;
                }
            }

            // ==========================================
            // ADD OR RESTORE SELECTED MODULES
            // ==========================================

            foreach (var moduleName in moduleNames)
            {
                var existingModule = existingModules
                    .Where(x => string.Equals(
                        x.ModuleName,
                        moduleName,
                        StringComparison.OrdinalIgnoreCase))
                    .OrderBy(x => x.IsDeleted)
                    .ThenBy(x => x.ModuleId)
                    .FirstOrDefault();

                if (existingModule is null)
                {
                    await _moduleService.CreateForTenantAsync(
                        tenantId,
                        new TenantModuleCreateDto
                        {
                            ModuleName = moduleName,
                            IsActive = true
                        },
                        cancellationToken);
                }
                else if (existingModule.IsDeleted ||
                         !existingModule.IsActive)
                {
                    existingModule.IsDeleted = false;
                    existingModule.IsActive = true;

                    existingModule.UpdatedAt = now;
                    existingModule.UpdatedBy = updatedBy;
                }
            }
            // ==========================================
            // UPDATE ADMINISTRATOR
            // ==========================================

            if (dto.Administrator != null)
            {
                await SaveAdministratorAsync(
                    tenantId,
                    dto.Administrator,
                    updatedBy,
                    cancellationToken);
            }

            // ==========================================
            // UPDATE SUBSCRIPTION PLAN
            // ==========================================

            if (dto.PlanId.HasValue)
            {
                await SaveSubscriptionAsync(
                    tenantId,
                    dto.PlanId.Value,
                    updatedBy,
                    cancellationToken);
            }

            // ==========================================
            // SAVE AND COMMIT
            // ==========================================

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return true;
        }

        private async Task SaveAdministratorAsync(
    int tenantId,
    OnboardingAdministratorDto dto,
    string currentUserId,
    CancellationToken cancellationToken = default)
        {
            var email = dto.Email.Trim();
            var fullName = dto.FullName.Trim();

            const string tenantRoleCode = "TenantAdmin";
            const string identityRoleName = "Admin";

            var now = DateTime.UtcNow;

            // VALIDATE ADMINISTRATOR ROLE

            if (!string.Equals(
                dto.RoleCode?.Trim(),
                tenantRoleCode,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ValidationException(
                    "Invalid administrator role.");
            }

            // CHECK IDENTITY ROLE

            if (!await _roleManager.RoleExistsAsync(identityRoleName))
            {
                throw new ValidationException(
                    "Admin identity role does not exist.");
            }

            // GET EXISTING ADMINISTRATOR

            var existingAdminIds = await (
                from tenantUser in _context.TenantUsers

                join userRole in _context.TenantUserRoles
                    on tenantUser.TenantUserId
                    equals userRole.TenantUserId

                join role in _context.TenantRoles
                    on userRole.TenantRoleId
                    equals role.TenantRoleId

                where tenantUser.TenantId == tenantId
                    && userRole.TenantId == tenantId
                    && role.TenantId == tenantId
                    && tenantUser.IsActive
                    && !tenantUser.IsDeleted
                    && userRole.IsActive
                    && !userRole.IsDeleted
                    && role.IsActive == true
                    && role.IsDeleted == false
                    && role.Code == tenantRoleCode

                select tenantUser.UserId
            )
            .Distinct()
            .ToListAsync(cancellationToken);

            if (existingAdminIds.Count > 1)
            {
                throw new ValidationException(
                    "Multiple administrators found.");
            }

            var existingAdminId =
                existingAdminIds.FirstOrDefault();

            var emailUser =
                await _userManager.FindByEmailAsync(email);

            // UPDATE EXISTING ADMINISTRATOR

            if (existingAdminId != null)
            {
                var existingAdmin =
                    await _userManager.FindByIdAsync(existingAdminId);

                if (existingAdmin == null ||
                    existingAdmin.TenantId != tenantId)
                {
                    throw new ValidationException(
                        "Invalid administrator account.");
                }

                if (await _userManager.IsInRoleAsync(
                    existingAdmin, "SuperAdmin"))
                {
                    throw new ValidationException(
                        "SuperAdmin account cannot be modified.");
                }

                if (emailUser != null &&
                    emailUser.Id != existingAdmin.Id)
                {
                    throw new ValidationException(
                        "Email is already registered.");
                }

                // Email change requires verification workflow
                if (!string.Equals(
                    existingAdmin.Email,
                    email,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new ValidationException(
                        "Administrator email change requires verification.");
                }

                existingAdmin.FullName = fullName;

                var updateResult =
                    await _userManager.UpdateAsync(existingAdmin);

                EnsureIdentitySuccess(updateResult);

                return;
            }

            // PREVENT DUPLICATE ACCOUNT

            if (emailUser != null)
            {
                throw new ValidationException(
                    "Email is already registered.");
            }

            // CREATE ADMINISTRATOR ACCOUNT

            var adminUser = new AppUser
            {
                TenantId = tenantId,
                FullName = fullName,
                UserName = email,
                Email = email,
                EmailConfirmed = false
            };

            const string defaultPassword = "Admin@123" +
                "";
            var createResult =
                await _userManager.CreateAsync(adminUser, defaultPassword);

            EnsureIdentitySuccess(createResult);

            // ASSIGN IDENTITY ROLE

            var identityRoleResult =
                await _userManager.AddToRoleAsync(
                    adminUser,
                    identityRoleName);

            EnsureIdentitySuccess(identityRoleResult);

            // GET OR CREATE TENANT ROLE

            var tenantRole = await _context.TenantRoles
                .FirstOrDefaultAsync(
                    x => x.TenantId == tenantId &&
                         x.Code == tenantRoleCode,
                    cancellationToken);

            if (tenantRole == null)
            {
                tenantRole = new TenantRole
                {
                    TenantId = tenantId,
                    Code = tenantRoleCode,
                    Name = "Tenant Administrator",
                    Description = "Tenant administrator role",
                    IsSystemRole = true,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = now,
                    CreatedBy = currentUserId
                };

                _context.TenantRoles.Add(tenantRole);

                await _context.SaveChangesAsync(
                    cancellationToken);
            }
            else if (tenantRole.IsDeleted != false ||
                     tenantRole.IsActive != true)
            {
                throw new ValidationException(
                    "Tenant administrator role is inactive.");
            }

            // CREATE TENANT USER

            var tenantUserResponse =
                await _tenantUserService.CreateAsync(
                    tenantId,
                    currentUserId,
                    new TenantUserCreateDto
                    {
                        UserId = adminUser.Id,
                        IsPrimary = true,
                        Status = 1
                    });

            // ASSIGN TENANT ROLE

            await _tenantUserRoleService.CreateAsync(
                tenantId,
                currentUserId,
                new TenantUserRoleCreateDto
                {
                    TenantUserId =
                        tenantUserResponse.TenantUserId,

                    TenantRoleId =
                        tenantRole.TenantRoleId
                });
        }
        private static void EnsureIdentitySuccess(
            IdentityResult result)
        {
            if (!result.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    result.Errors.Select(x => x.Description));

                throw new ValidationException(errors);
            }
        }

        private async Task<TenantOnboardingResponseDto>
        MapToOnboardingResponseAsync(
        Tenant tenant,
        CancellationToken cancellationToken = default)
        {
            // ==========================================
            // CONTACT
            // ==========================================

            var contact = await _context.TenantContacts
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenant.TenantId &&
                    !x.IsDeleted &&
                    x.IsActive)
                .OrderBy(x => x.TenantContactId)
                .FirstOrDefaultAsync(cancellationToken);
            // ==========================================
            // ADMINISTRATOR
            // ==========================================

            var administrator = await (
                from tenantUser in _context.TenantUsers.AsNoTracking()

                join user in _context.Users.AsNoTracking()
                    on tenantUser.UserId equals user.Id

                join userRole in _context.TenantUserRoles.AsNoTracking()
                    on tenantUser.TenantUserId equals userRole.TenantUserId

                join role in _context.TenantRoles.AsNoTracking()
                    on userRole.TenantRoleId equals role.TenantRoleId

                where tenantUser.TenantId == tenant.TenantId
                    && user.TenantId == tenant.TenantId
                    && userRole.TenantId == tenant.TenantId
                    && role.TenantId == tenant.TenantId

                    && tenantUser.IsActive
                    && !tenantUser.IsDeleted

                    && userRole.IsActive
                    && !userRole.IsDeleted

                    && role.IsActive == true
                    && role.IsDeleted == false

                    && role.Code == "TenantAdmin"

                orderby tenantUser.IsPrimary descending,
                        tenantUser.TenantUserId

                select new OnboardingAdministratorDto
                {
                    FullName = user.FullName,
                    Email = user.Email ?? string.Empty,
                    RoleCode = role.Code
                }
            ).FirstOrDefaultAsync(cancellationToken);
            // ==========================================
            // SUBSCRIPTION
            // ==========================================

            var subscription = await _context.TenantSubscriptions
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenant.TenantId &&
                    x.IsCurrent &&
                    !x.IsDeleted)
                .OrderByDescending(x => x.TenantSubscriptionId)
                .FirstOrDefaultAsync(cancellationToken);

            // ==========================================
            // MODULES
            // ==========================================

            var moduleNames = await _context.TenantModules
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenant.TenantId &&
                    !x.IsDeleted &&
                    x.IsActive)
                .OrderBy(x => x.ModuleName)
                .Select(x => x.ModuleName)
                .ToListAsync(cancellationToken);

            // ==========================================
            // RESPONSE
            // ==========================================

            return new TenantOnboardingResponseDto
            {
                TenantId = tenant.TenantId,

                Organization = new OnboardingOrganizationDto
                {
                    TenantCode = tenant.TenantCode,
                    TenantName = tenant.TenantName,
                    DisplayName = tenant.DisplayName,
                    BusinessType = tenant.BusinessType,
                    Subdomain = tenant.Slug
                },

                TenantContactId = contact?.TenantContactId,

                Contact = contact is null
                    ? null
                    : new TenantContactCreateDto
                    {
                        ContactPersonName = contact.ContactPersonName,
                        Email = contact.Email,
                        PhoneNumber = contact.PhoneNumber,
                        GSTIN = contact.GSTIN,
                        PAN = contact.PAN,
                        City = contact.City,
                        State = contact.State,
                        PinCode = contact.PinCode,
                        Address = contact.Address
                    },

                // Pending administrator integration
                Administrator = administrator,

                PlanId = subscription?.SubscriptionPlanId,

                SubscriptionPlanPriceId =
                    subscription?.SubscriptionPlanPriceId,

                TenantSubscriptionId =
                    subscription?.TenantSubscriptionId,

                ModuleNames = moduleNames,

                IsActive = tenant.IsActive ?? false
            };
        }

        private async Task SaveSubscriptionAsync(
    int tenantId,
    int planId,
    string currentUserId,
    CancellationToken cancellationToken = default)
        {
            var now = DateTime.Now;

            // GET CURRENT SUBSCRIPTION

            var existingSubscription =
                await _context.TenantSubscriptions
                    .FirstOrDefaultAsync(
                        x => x.TenantId == tenantId &&
                             x.IsCurrent &&
                             !x.IsDeleted,
                        cancellationToken);

            // SAME PLAN - NO CHANGES REQUIRED

            if (existingSubscription != null &&
                existingSubscription.SubscriptionPlanId == planId)
            {
                return;
            }

            // VALIDATE PLAN

            var plan = await _context.SubscriptionPlans
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.SubscriptionPlanId == planId &&
                         x.IsActive &&
                         !x.IsDeleted,
                    cancellationToken);

            if (plan == null)
            {
                throw new ValidationException(
                    "Please select an active subscription plan.");
            }

            // GET ACTIVE MONTHLY PRICE

            var planPrice =
                await _context.SubscriptionPlanPrices
                    .AsNoTracking()
                    .Where(x =>
                        x.SubscriptionPlanId == planId &&
                        x.BillingCycle == BillingCycle.Monthly &&
                        x.CurrencyCode == "INR" &&
                        x.IsActive &&
                        !x.IsDeleted &&
                        x.EffectiveFrom <= now &&
                        (x.EffectiveTo == null ||
                         x.EffectiveTo > now))
                    .OrderByDescending(x => x.EffectiveFrom)
                    .ThenByDescending(
                        x => x.SubscriptionPlanPriceId)
                    .FirstOrDefaultAsync(cancellationToken);

            if (planPrice == null)
            {
                throw new ValidationException(
                    "No active monthly price is available.");
            }

            // ==========================================
            // PROTECT EXISTING SUBSCRIPTION
            // ==========================================

            if (existingSubscription != null)
            {
                var isFreeTrial =
                    existingSubscription.Status ==
                        TenantSubscriptionStatus.Trial &&
                    existingSubscription.SubscriptionAmount == 0 &&
                    existingSubscription.SetupFee == 0;

                var isPendingPayment =
                    existingSubscription.Status ==
                        TenantSubscriptionStatus.PendingPayment;

                var hasExternalBilling =
                    !string.IsNullOrWhiteSpace(
                        existingSubscription.PaymentProvider) ||

                    !string.IsNullOrWhiteSpace(
                        existingSubscription.ExternalSubscriptionId) ||

                    !string.IsNullOrWhiteSpace(
                        existingSubscription.ExternalCustomerId) ||

                    existingSubscription.LastRenewedAt != null;

                if ((!isFreeTrial && !isPendingPayment) ||
                    hasExternalBilling)
                {
                    throw new ValidationException(
                        "Existing subscription requires a dedicated plan change workflow.");
                }

                // PRESERVE PREVIOUS SUBSCRIPTION HISTORY

                existingSubscription.IsCurrent = false;
                existingSubscription.IsActive = false;

                existingSubscription.Status =
                    TenantSubscriptionStatus.Cancelled;

                existingSubscription.EndDate = now;
                existingSubscription.CancelledAt = now;

                existingSubscription.CancellationReason =
                    "Plan changed during tenant onboarding.";

                existingSubscription.UpdatedAt = now;
                existingSubscription.UpdatedBy = currentUserId;

                await _context.SaveChangesAsync(
                    cancellationToken);
            }

            // SUBSCRIPTION STATUS

            var isFreePlan =
                plan.IsFree &&
                planPrice.SellingPrice == 0 &&
                planPrice.SetupFee == 0;

            // Prevent repeated trial assignment

            var previousTrialExists =
                await _context.TenantSubscriptions
                    .AnyAsync(
                        x => x.TenantId == tenantId &&
                             x.TrialStartDate != null,
                        cancellationToken);

            var hasTrial =
                plan.TrialDays > 0 &&
                !previousTrialExists;

            if (plan.TrialDays > 0 && previousTrialExists)
            {
                throw new ValidationException(
                    "Tenant has already used a trial subscription.");
            }

            var status = hasTrial
                ? TenantSubscriptionStatus.Trial
                : isFreePlan
                    ? TenantSubscriptionStatus.Active
                    : TenantSubscriptionStatus.PendingPayment;

            DateTime? trialEndDate = hasTrial
                ? now.AddDays(plan.TrialDays)
                : null;

            DateTime? periodEnd = hasTrial
                ? trialEndDate
                : isFreePlan
                    ? now.AddMonths(1)
                    : null;

            // CREATE NEW SUBSCRIPTION

            await _tenantSubscriptionService.CreateAsync(
                new TenantSubscriptionCreateDto
                {
                    TenantId = tenantId,

                    SubscriptionPlanId =
                        plan.SubscriptionPlanId,

                    SubscriptionPlanPriceId =
                        planPrice.SubscriptionPlanPriceId,

                    BillingCycle = planPrice.BillingCycle,

                    CurrencyCode = planPrice.CurrencyCode,

                    SubscriptionAmount =
                        planPrice.SellingPrice,

                    SetupFee = planPrice.SetupFee,

                    TaxPercentage =
                        planPrice.TaxPercentage,

                    IsTaxInclusive =
                        planPrice.IsTaxInclusive,

                    StartDate = now,

                    CurrentPeriodStart =
                        isFreePlan || hasTrial ? now : null,

                    CurrentPeriodEnd = periodEnd,

                    TrialStartDate =
                        hasTrial ? now : null,

                    TrialEndDate = trialEndDate,

                    NextBillingDate =
                        !isFreePlan && hasTrial
                            ? trialEndDate
                            : null,

                    AutoRenew = false,

                    CancelAtPeriodEnd = false,

                    IsCurrent = true,

                    Status = status,

                    IsActive = true
                },
                currentUserId);
        }

        private async Task EnsureDefaultStaffRoleAsync(
    int tenantId,
    string currentUserId,
    CancellationToken cancellationToken = default)
        {
            var existingRole = await _context.TenantRoles
                .FirstOrDefaultAsync(
                    x => x.TenantId == tenantId &&
                         x.Code == "STAFF",
                    cancellationToken);

            if (existingRole != null)
            {
                if (existingRole.IsActive != true ||
                    existingRole.IsDeleted != false)
                {
                    throw new ValidationException(
                        "Default STAFF role is inactive.");
                }

                return;
            }

            var staffRole = new TenantRole
            {
                TenantId = tenantId,
                Code = "STAFF",
                Name = "Staff",
                Description = "Default staff role",
                IsSystemRole = false,
                IsActive = true,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = currentUserId
            };

            _context.TenantRoles.Add(staffRole);

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}