using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Domain.Enums;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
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

        public TenantOnboardingService(
            ArthaNitiDbContext context,
            ITenantService tenantService,
            ITenantContactService contactService,
            ITenantDomainService domainService,
            ISubscriptionPlanService subscriptionService,
            ITenantModuleService moduleService,
            ITenantSubscriptionService tenantSubscriptionService,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _tenantService = tenantService;
            _contactService = contactService;
            _domainService = domainService;
            _subscriptionService = subscriptionService;
            _moduleService = moduleService;

            _tenantSubscriptionService = tenantSubscriptionService;
            _httpContextAccessor = httpContextAccessor;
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

                    Status = 1,
                    IsActive = true
                },
                cancellationToken);

            var tenantId = tenant.TenantId;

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

            // Pending administrator service integration.

            // ================================================
            // 9. CREATE TENANT SUBSCRIPTION
            // ================================================

            var isFreePlan =
                plan.IsFree &&
                planPrice.SellingPrice == 0 &&
                planPrice.SetupFee == 0;

            var hasTrial =
                !isFreePlan && plan.TrialDays > 0;

            var subscriptionStatus = isFreePlan
                ? TenantSubscriptionStatus.Active
                : hasTrial
                    ? TenantSubscriptionStatus.Trial
                    : TenantSubscriptionStatus.PendingPayment;

            DateTime? trialEndDate = hasTrial
                ? now.AddDays(plan.TrialDays)
                : null;

            DateTime? currentPeriodEnd = isFreePlan
                ? now.AddMonths(1)
                : trialEndDate;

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
            // SAVE AND COMMIT
            // ==========================================

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return true;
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
                Administrator = null,

                PlanId = subscription?.SubscriptionPlanId,

                SubscriptionPlanPriceId =
                    subscription?.SubscriptionPlanPriceId,

                TenantSubscriptionId =
                    subscription?.TenantSubscriptionId,

                ModuleNames = moduleNames,

                IsActive = tenant.IsActive ?? false
            };
        }
    }
}