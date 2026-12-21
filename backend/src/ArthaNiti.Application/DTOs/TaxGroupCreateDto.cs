
using System;
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.DTOs
{
    public class TaxGroupCreateDto
    {
        [Required]
        [StringLength(150)]
        public string GroupName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime? EffectiveFrom { get; set; }

        public DateTime? EffectiveTo { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
