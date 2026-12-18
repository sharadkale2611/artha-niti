namespace ArthaNiti.Application.DTOs.Client
{
    public class ClientStageDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public int ProgressPercent { get; set; }
        public bool IsActive { get; set; }
    }

    public class ClientGroupDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class ClientAssignedUserDto
    {
        public int TenantUserId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
