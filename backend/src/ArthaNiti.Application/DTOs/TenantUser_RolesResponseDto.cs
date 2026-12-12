
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class TenantUser_RolesResponseDto
    {
        public int TenantUserRoleId { get; set; }

        public int TenantId { get; set; }

        public int TenantUserId { get; set; }

        public int TenantRoleId { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
