using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Enums;
using ArthaNiti.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace ArthaNiti.Infrastructure.Services
{

    public class TenantOnboardingService : ITenantOnboardingService
    {
        public Task<int> CreateAsync(
            TenantOnboardingCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException(
                "Tenant onboarding is pending service integration.");
        }

        //public class TenantOnboardingService : ITenantOnboardingService
        //{
        //    private readonly ArthaNitiDbContext _context;
        //    private readonly ITenantService _tenantService;
        //    private readonly ITenantContactService _contactService;
        //    private readonly ITenantDomainService _domainService;
        //    private readonly IOnboardingAdministratorService _administratorService;
        //    private readonly IOnboardingSubscriptionService _subscriptionService;
        //    private readonly IOnboardingModuleService _moduleService;

        //    public TenantOnboardingService(
        //        ArthaNitiDbContext context,
        //        ITenantService tenantService,
        //        ITenantContactService contactService,
        //        ITenantDomainService domainService,
        //        IOnboardingAdministratorService administratorService,
        //        IOnboardingSubscriptionService subscriptionService,
        //        IOnboardingModuleService moduleService)
        //    {
        //        _context = context;
        //        _tenantService = tenantService;
        //        _contactService = contactService;
        //        _domainService = domainService;
        //        _administratorService = administratorService;
        //        _subscriptionService = subscriptionService;
        //        _moduleService = moduleService;
        //    }

        //    public async Task<int> CreateAsync(
        //        TenantOnboardingCreateDto dto,
        //        CancellationToken cancellationToken = default)
        //    {
        //        var organization = dto.Organization;
        //        var subdomain = organization.Subdomain.Trim().ToLowerInvariant();

        //        if (!Regex.IsMatch(subdomain, @"\A[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?\z"))
        //        {
        //            throw new ValidationException(
        //                "Enter a valid subdomain, for example 'btdservices'.");
        //        }

        //            if (dto.ModuleNames.Any(name =>
        //                string.IsNullOrWhiteSpace(name) || name.Trim().Length > 100))
        //        {
        //            throw new ValidationException(
        //                "Each module name must contain between 1 and 100 characters.");
        //        }

        //        var moduleNames = dto.ModuleNames
        //            .Select(name => name.Trim())
        //            .Distinct(StringComparer.OrdinalIgnoreCase)
        //            .ToArray();

        //        await using var transaction =
        //            await _context.Database.BeginTransactionAsync(cancellationToken);

        //        var tenant = await _tenantService.CreateAsync(
        //            new TenantCreateDto
        //            {
        //                TenantCode = organization.TenantCode.Trim(),
        //                TenantName = organization.TenantName.Trim(),
        //                DisplayName = organization.DisplayName?.Trim(),
        //                BusinessType = organization.BusinessType?.Trim(),
        //                Slug = subdomain,
        //                Status = 1,
        //                IsActive = true
        //            },
        //            cancellationToken);

        //        var tenantId = tenant.TenantId;

        //            await _domainService.CreateForTenantAsync(
        //                tenantId,
        //                new TenantDomainCreateDto
        //                {
        //                    DomainName = $"{subdomain}.arthaniti.in",
        //                    DomainType = DomainType.Subdomain,
        //                    IsPrimary = true,
        //                    IsActive = true
        //                },
        //                cancellationToken);

        //        await _contactService.CreateAsync(
        //                tenantId,
        //                dto.Contact,
        //                cancellationToken);
        //        await _administratorService.AssignAsync(
        //            tenantId, dto.Administrator, cancellationToken);

        //        await _subscriptionService.AssignPlanAsync(
        //            tenantId, dto.PlanId, cancellationToken);

        //        await _moduleService.EnableModulesAsync(
        //            tenantId, dto.PlanId, moduleNames, cancellationToken);

        //        await transaction.CommitAsync(cancellationToken);

        //        return tenantId;
        //    }
        //}
    }
}
