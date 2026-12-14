namespace ArthaNiti.Application.TenantUsers.DTOs;

public class TenantUserProvisionResponseDto
{
    public TenantUserResponseDto User { get; set; } = new();

    public string TemporaryPassword { get; set; } = string.Empty;
}
