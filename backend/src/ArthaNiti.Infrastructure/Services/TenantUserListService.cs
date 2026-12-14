using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Infrastructure.Services
{
    public class TenantUserListService : ITenantUserListService
    {
        private readonly ArthaNitiDbContext _context;

        public TenantUserListService(ArthaNitiDbContext context)
        {
            _context = context;
        }

        public async Task<List<TenantUserListDto>> GetAllAsync(int tenantId)
        {
            return await (
                from tenantUser in _context.Set<TenantUser>().AsNoTracking()
                join appUser in _context.Users.AsNoTracking()
                    on tenantUser.UserId equals appUser.Id
                where tenantUser.TenantId == tenantId
                      && !tenantUser.IsDeleted
                      && appUser.TenantId == tenantId
                orderby tenantUser.TenantUserId descending
                select new TenantUserListDto
                {
                    TenantUserId = tenantUser.TenantUserId,
                    TenantId = tenantUser.TenantId,
                    UserId = tenantUser.UserId,
                    FullName = appUser.FullName,
                    Email = appUser.Email ?? string.Empty,
                    IsPrimary = tenantUser.IsPrimary,
                    Status = tenantUser.Status,
                    JoinedAt = tenantUser.JoinedAt,
                    IsActive = tenantUser.IsActive
                }
            ).ToListAsync();
        }
    }
}
