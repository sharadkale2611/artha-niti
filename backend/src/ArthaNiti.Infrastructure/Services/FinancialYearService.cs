
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Infrastructure.Services
{
    public class FinancialYearService : IFinancialYearService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly ILogger<FinancialYearService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FinancialYearService(
            ArthaNitiDbContext context,
            ILogger<FinancialYearService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        // GET ALL
        public async Task<List<FinancialYearResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetCurrentTenantId();

            return await _context.FinancialYears
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.IsActive &&
                    !x.IsDeleted)
                .OrderByDescending(x => x.StartDate)
                .Select(x => new FinancialYearResponseDto
                {
                    FinancialYearId = x.FinancialYearId,
                    TenantId = x.TenantId,
                    YearName = x.YearName,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    IsActive = x.IsActive,
                    IsDeleted = x.IsDeleted,
                    CreatedAt = x.CreatedAt,
                    CreatedBy = x.CreatedBy,
                    UpdatedAt = x.UpdatedAt,
                    UpdatedBy = x.UpdatedBy
                })
                .ToListAsync(cancellationToken);
        }

        // GET BY ID
        public async Task<FinancialYearResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetCurrentTenantId();

            return await _context.FinancialYears
                .AsNoTracking()
                .Where(x =>
                    x.FinancialYearId == id &&
                    x.TenantId == tenantId &&
                    x.IsActive &&
                    !x.IsDeleted)
                .Select(x => new FinancialYearResponseDto
                {
                    FinancialYearId = x.FinancialYearId,
                    TenantId = x.TenantId,
                    YearName = x.YearName,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    IsActive = x.IsActive,
                    IsDeleted = x.IsDeleted,
                    CreatedAt = x.CreatedAt,
                    CreatedBy = x.CreatedBy,
                    UpdatedAt = x.UpdatedAt,
                    UpdatedBy = x.UpdatedBy
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        // CREATE
        //public async Task<FinancialYearResponseDto> CreateAsync(
        //    FinancialYearCreateDto dto,
        //    CancellationToken cancellationToken = default)
        //{
        //    if (dto.EndDate.Date < dto.StartDate.Date)
        //    {
        //        throw new ArgumentException(
        //            "End date cannot be earlier than start date.");
        //    }

        //    // Temporary tenant assignment.
        //    // Replace with authenticated user's TenantId.
        //    int tenantId = 1;

        //    string yearName = dto.YearName.Trim();

        //    bool duplicate = await _context.FinancialYears.AnyAsync(
        //        x => x.TenantId == tenantId &&
        //             x.YearName == yearName &&
        //             !x.IsDeleted,
        //        cancellationToken);

        //    if (duplicate)
        //    {
        //        throw new InvalidOperationException(
        //            "Financial year already exists.");
        //    }

        //    bool overlap = await _context.FinancialYears.AnyAsync(
        //        x => x.TenantId == tenantId &&
        //             !x.IsDeleted &&
        //             dto.StartDate.Date <= x.EndDate &&
        //             dto.EndDate.Date >= x.StartDate,
        //        cancellationToken);

        //    if (overlap)
        //    {
        //        throw new InvalidOperationException(
        //            "Financial year date range overlaps an existing year.");
        //    }

        //    using var transaction =
        //        await _context.Database.BeginTransactionAsync(
        //            cancellationToken);

        //    var entity = new FinancialYear
        //    {
        //        TenantId = tenantId,
        //        YearName = yearName,
        //        StartDate = dto.StartDate.Date,
        //        EndDate = dto.EndDate.Date,
        //        IsActive = dto.IsActive,
        //        IsDeleted = false,
        //        CreatedAt = DateTime.Now,
        //        CreatedBy = GetCurrentUserId()
        //    };

        //    _context.FinancialYears.Add(entity);

        //    await _context.SaveChangesAsync(cancellationToken);
        //    await transaction.CommitAsync(cancellationToken);

        //    return (await GetByIdAsync(
        //        entity.FinancialYearId,
        //        cancellationToken))!;
        //}
        public async Task<FinancialYearResponseDto> CreateAsync(
    FinancialYearCreateDto dto,
    CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.YearName))
                throw new ArgumentException("Financial year name is required.");

            if (dto.StartDate == default || dto.EndDate == default)
                throw new ArgumentException("Start date and end date are required.");

            if (dto.EndDate.Date < dto.StartDate.Date)
            {
                throw new ArgumentException(
                    "End date cannot be earlier than start date.");
            }

            // Temporary TenantId
            // Replace with logged-in user's TenantId.
            int tenantId = 1;

            string yearName = dto.YearName.Trim();

            // Check duplicate financial year
            bool duplicate = await _context.FinancialYears.AnyAsync(
                x => x.TenantId == tenantId &&
                     x.YearName.ToLower() == yearName.ToLower() &&
                     !x.IsDeleted,
                cancellationToken);

            if (duplicate)
            {
                throw new InvalidOperationException(
                    "Financial year already exists.");
            }

            // Check overlapping financial year dates
            bool overlap = await _context.FinancialYears.AnyAsync(
                x => x.TenantId == tenantId &&
                     !x.IsDeleted &&
                     dto.StartDate.Date <= x.EndDate &&
                     dto.EndDate.Date >= x.StartDate,
                cancellationToken);

            if (overlap)
            {
                throw new InvalidOperationException(
                    "Financial year date range overlaps an existing year.");
            }

            var entity = new FinancialYear
            {
                TenantId = tenantId,
                YearName = yearName,
                StartDate = dto.StartDate.Date,
                EndDate = dto.EndDate.Date,
                IsActive = dto.IsActive,
                IsDeleted = false,
                CreatedAt = DateTime.Now,
                CreatedBy = GetCurrentUserId(),
                UpdatedAt = null,
                UpdatedBy = null
            };

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        cancellationToken);

                _context.FinancialYears.Add(entity);

                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Financial Year insert failed. Inner Exception: {Error}",
                    ex.InnerException?.Message);

                throw new InvalidOperationException(
                    $"Failed to save financial year: {ex.InnerException?.Message ?? ex.Message}",
                    ex);
            }

            var response = await GetByIdAsync(
                entity.FinancialYearId,
                cancellationToken);

            return response ?? throw new InvalidOperationException(
                "Financial year created but could not be retrieved.");
        }

        // UPDATE
        public async Task<FinancialYearResponseDto?> UpdateAsync(
            int id,
            FinancialYearUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            if (dto.EndDate.Date < dto.StartDate.Date)
            {
                throw new ArgumentException(
                    "End date cannot be earlier than start date.");
            }

            int tenantId = 1; // Replace with authenticated user's TenantId.

            var entity = await _context.FinancialYears
                .FirstOrDefaultAsync(
                    x => x.FinancialYearId == id &&
                         x.TenantId == tenantId &&
                         !x.IsDeleted,
                    cancellationToken);

            if (entity == null)
                return null;

            string yearName = dto.YearName.Trim();

            bool duplicate = await _context.FinancialYears.AnyAsync(
                x => x.TenantId == tenantId &&
                     x.FinancialYearId != id &&
                     x.YearName == yearName &&
                     !x.IsDeleted,
                cancellationToken);

            if (duplicate)
            {
                throw new InvalidOperationException(
                    "Financial year already exists.");
            }

            bool overlap = await _context.FinancialYears.AnyAsync(
                x => x.TenantId == tenantId &&
                     x.FinancialYearId != id &&
                     !x.IsDeleted &&
                     dto.StartDate.Date <= x.EndDate &&
                     dto.EndDate.Date >= x.StartDate,
                cancellationToken);

            if (overlap)
            {
                throw new InvalidOperationException(
                    "Financial year date range overlaps an existing year.");
            }

            using var transaction =
                await _context.Database.BeginTransactionAsync(
                    cancellationToken);

            entity.YearName = yearName;
            entity.StartDate = dto.StartDate.Date;
            entity.EndDate = dto.EndDate.Date;
            entity.IsActive = dto.IsActive;
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = GetCurrentUserId();

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return await GetByIdAsync(id, cancellationToken);
        }

        // UPDATE STATUS
        public async Task<bool> UpdateStatusAsync(
            int id,
            bool isActive,
            CancellationToken cancellationToken = default)
        {
            int tenantId = 1; // Replace with authenticated user's TenantId.

            var entity = await _context.FinancialYears
                .FirstOrDefaultAsync(
                    x => x.FinancialYearId == id &&
                         x.TenantId == tenantId &&
                         !x.IsDeleted,
                    cancellationToken);

            if (entity == null)
                return false;

            entity.IsActive = isActive;
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = GetCurrentUserId();

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        // SOFT DELETE
        public async Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            int tenantId = 1; // Replace with authenticated user's TenantId.

            var entity = await _context.FinancialYears
                .FirstOrDefaultAsync(
                    x => x.FinancialYearId == id &&
                         x.TenantId == tenantId &&
                         !x.IsDeleted,
                    cancellationToken);

            if (entity == null)
                return false;

            entity.IsDeleted = true;
            entity.IsActive = false;
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = GetCurrentUserId();

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        // GET CURRENT USER ID
        private string? GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?
                .User?
                .FindFirst(ClaimTypes.NameIdentifier)?
                .Value;
        }

        private int GetCurrentTenantId()
        {
            var tenantIdClaim = _httpContextAccessor.HttpContext?
                .User?
                .FindFirst("TenantId")?.Value;

            if (string.IsNullOrWhiteSpace(tenantIdClaim) ||
                !int.TryParse(tenantIdClaim, out int tenantId))
            {
                throw new UnauthorizedAccessException(
                    "TenantId not found in logged-in user claims.");
            }

            return tenantId;
        }
    }
}
