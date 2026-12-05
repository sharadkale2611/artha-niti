using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class TenantSubscriptionHistoryResponseDto
    {
        public int TenantSubscriptionHistoryId { get; set; }

        public int TenantId { get; set; }
        public int TenantSubscriptionId { get; set; }

        public int? PreviousSubscriptionPlanId { get; set; }
        public int? NewSubscriptionPlanId { get; set; }

        public int? PreviousSubscriptionPlanPriceId { get; set; }
        public int? NewSubscriptionPlanPriceId { get; set; }

        public int? PreviousStatus { get; set; }
        public int? NewStatus { get; set; }

        public int? PreviousBillingCycle { get; set; }
        public int? NewBillingCycle { get; set; }

        public decimal? PreviousAmount { get; set; }
        public decimal? NewAmount { get; set; }

        public DateTime? PreviousEndDate { get; set; }
        public DateTime? NewEndDate { get; set; }

        public string? CurrencyCode { get; set; }

        public int ActionType { get; set; }

        public string? Reason { get; set; }
        public string? Remarks { get; set; }

        public DateTime EffectiveDate { get; set; }

        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
