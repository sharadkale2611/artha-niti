using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class TenantSubscriptionHistoryCreateDto
    {
        [Required]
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

        [StringLength(3)]
        public string? CurrencyCode { get; set; }

        [Required]
        [Range(1, 11)]
        public int ActionType { get; set; }

        [StringLength(500)]
        public string? Reason { get; set; }

        [StringLength(1000)]
        public string? Remarks { get; set; }

        public DateTime? EffectiveDate { get; set; }
        public bool IsActive { get; set; } = true;

    }
}
