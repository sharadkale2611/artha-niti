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

    [Required]
    [RegularExpression("^(Tenant Admin|Manager|Read-only User|Partner|Accountant|Staff)$")]
    public string DefaultRole { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(active|inactive)$")]
    public string Status { get; set; } = "active";
}
