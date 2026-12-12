using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class OrganizationProfileResponseDto
    {
        // Organization
        public int TenantId { get; set; }
        public string TenantCode { get; set; } = string.Empty;
        public string TenantName { get; set; } = string.Empty;
        public string? DisplayName { get; set; }
        public string? BusinessType { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Logo { get; set; }

        // Contact and Address
        public string? ContactPersonName { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactPhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PinCode { get; set; }
        public string? GSTIN { get; set; }
        public string? PAN { get; set; }

        // Domain
        public string? DomainName { get; set; }
        public string? DomainType { get; set; }
        public bool IsDomainVerified { get; set; }
        public bool IsPrimaryDomain { get; set; }

        // Subscription
        public string? SubscriptionPlanName { get; set; }
        public string? BillingCycle { get; set; }
        public decimal? SubscriptionAmount { get; set; }
        public string? CurrencyCode { get; set; }
        public DateTime? SubscriptionStartDate { get; set; }
        public DateTime? SubscriptionEndDate { get; set; }
        public DateTime? NextBillingDate { get; set; }
        public string? SubscriptionStatus { get; set; }

        // Status
        public bool IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
