using ArthaNiti.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.Interfaces
{
    public interface ITenantUserListService
    {
        Task<List<TenantUserListDto>> GetAllAsync(int tenantId);
    }
}
