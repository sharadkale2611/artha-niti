using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.TenantUsers.DTOs;

public class TenantUserProvisionRequestDto
{
    [Required]
    [RegularExpression(@".*\S.*")]
    [StringLength(150, MinimumLength = 1)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [RegularExpression("^(ADMIN|MANAGER|STAFF|READ_ONLY)$")]
    public string? TenantRoleCode { get; set; }

    [Range(1, int.MaxValue)]
    public int? TenantRoleId { get; set; }

    [Required]
    [RegularExpression("^(active|inactive)$")]
    public string Status { get; set; } = "active";
}
