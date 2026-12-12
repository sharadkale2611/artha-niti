
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class TenantUser_RolesCreateDto
    {
        public int TenantUserId { get; set; }

        public int TenantRoleId { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
