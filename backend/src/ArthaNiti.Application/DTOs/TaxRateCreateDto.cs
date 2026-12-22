
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.TaxRates.DTOs;

public class TaxRateCreateDto
{
    [Required]
    [StringLength(100)]
    public string TaxName { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string TaxComponent { get; set; } = string.Empty;

    [StringLength(50)]
    public string? TaxType { get; set; }

    [Range(typeof(decimal), "0", "999999.99")]
    public decimal Rate { get; set; }

    [Required]
    public DateTime EffectiveFrom { get; set; }

    public DateTime? EffectiveTo { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
