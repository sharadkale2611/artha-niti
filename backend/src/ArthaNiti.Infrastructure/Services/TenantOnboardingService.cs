using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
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
    }
}