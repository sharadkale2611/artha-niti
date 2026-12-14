using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class SubscriptionPlanOnboardingDto
    {
        public int SubscriptionPlanId { get; set; }

        public int SubscriptionPlanPriceId { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal MonthlyPrice { get; set; }

        public string CurrencyCode { get; set; } = "INR";

        public long? MaxUsers { get; set; }

        public long? MaxBranches { get; set; }

        public decimal? StorageGb { get; set; }

        public bool IsUsersUnlimited { get; set; }

        public bool IsBranchesUnlimited { get; set; }

        public bool IsStorageUnlimited { get; set; }

        public int TrialDays { get; set; }

        public bool IsFree { get; set; }

        public bool IsPopular { get; set; }

        public bool IsActive { get; set; }
    }
}
