
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ArthaNiti.Infrastructure.Services
{
    public class DocumentTypeService : IDocumentTypeService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DocumentTypeService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        private string? GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?
                .User?
                .FindFirst(ClaimTypes.NameIdentifier)?
                .Value;
        }

        // Temporary tenant ID.
        // Replace with authenticated user's TenantId.
        private int GetCurrentTenantId()
        {
            return 1;
        }

        private static DocumentTypeResponseDto MapToResponse(
            DocumentType entity)
        {
            return new DocumentTypeResponseDto
            {
                DocumentTypeId = entity.DocumentTypeId,
                TenantId = entity.TenantId,
                TypeName = entity.TypeName,
                TypeCode = entity.TypeCode,
                Description = entity.Description,
                IsActive = entity.IsActive,
                IsDeleted = entity.IsDeleted,
                CreatedAt = entity.CreatedAt,
                CreatedBy = entity.CreatedBy,
                UpdatedAt = entity.UpdatedAt,
                UpdatedBy = entity.UpdatedBy
            };
        }

        public async Task<List<DocumentTypeResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetCurrentTenantId();

            var entities = await _context.DocumentTypes
                .AsNoTracking()
                .Where(x =>
                    (x.TenantId == tenantId || x.TenantId == null) &&
                    !x.IsDeleted)
                .OrderBy(x => x.TypeName)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        public async Task<DocumentTypeResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetCurrentTenantId();

            var entity = await _context.DocumentTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.DocumentTypeId == id &&
                         (x.TenantId == tenantId || x.TenantId == null) &&
                         !x.IsDeleted,
                    cancellationToken);

            return entity == null ? null : MapToResponse(entity);
        }

        public async Task<DocumentTypeResponseDto> CreateAsync(
            DocumentTypeCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetCurrentTenantId();

            string typeName = dto.TypeName.Trim();
            string typeCode = dto.TypeCode.Trim();

            if (string.IsNullOrWhiteSpace(typeName))
                throw new ArgumentException("Type name is required.");

            if (string.IsNullOrWhiteSpace(typeCode))
                throw new ArgumentException("Type code is required.");

            bool duplicateName = await _context.DocumentTypes
                .AnyAsync(x =>
                    (x.TenantId == tenantId || x.TenantId == null) &&
                    x.TypeName.ToLower() == typeName.ToLower() &&
                    !x.IsDeleted,
                    cancellationToken);

            if (duplicateName)
                throw new InvalidOperationException(
                    "Document type name already exists.");

            bool duplicateCode = await _context.DocumentTypes
                .AnyAsync(x =>
                    (x.TenantId == tenantId || x.TenantId == null) &&
                    x.TypeCode.ToLower() == typeCode.ToLower() &&
                    !x.IsDeleted,
                    cancellationToken);

            if (duplicateCode)
                throw new InvalidOperationException(
                    "Document type code already exists.");

            var entity = new DocumentType
            {
                TenantId = tenantId,
                TypeName = typeName,
                TypeCode = typeCode,
                Description = dto.Description?.Trim(),
                IsActive = dto.IsActive,
                IsDeleted = false,
                CreatedAt = DateTime.Now,
                CreatedBy = GetCurrentUserId()
            };

            _context.DocumentTypes.Add(entity);

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(entity);
        }

        public async Task<DocumentTypeResponseDto?> UpdateAsync(
            int id,
            DocumentTypeUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetCurrentTenantId();

            string typeName = dto.TypeName.Trim();
            string typeCode = dto.TypeCode.Trim();

            if (string.IsNullOrWhiteSpace(typeName))
                throw new ArgumentException("Type name is required.");

            if (string.IsNullOrWhiteSpace(typeCode))
                throw new ArgumentException("Type code is required.");

            var entity = await _context.DocumentTypes
                .FirstOrDefaultAsync(
                    x => x.DocumentTypeId == id &&
                         x.TenantId == tenantId &&
                         !x.IsDeleted,
                    cancellationToken);

            if (entity == null)
                return null;

            bool duplicateName = await _context.DocumentTypes
                .AnyAsync(x =>
                    (x.TenantId == tenantId || x.TenantId == null) &&
                    x.DocumentTypeId != id &&
                    x.TypeName.ToLower() == typeName.ToLower() &&
                    !x.IsDeleted,
                    cancellationToken);

            if (duplicateName)
                throw new InvalidOperationException(
                    "Document type name already exists.");

            bool duplicateCode = await _context.DocumentTypes
                .AnyAsync(x =>
                    (x.TenantId == tenantId || x.TenantId == null) &&
                    x.DocumentTypeId != id &&
                    x.TypeCode.ToLower() == typeCode.ToLower() &&
                    !x.IsDeleted,
                    cancellationToken);

            if (duplicateCode)
                throw new InvalidOperationException(
                    "Document type code already exists.");

            entity.TypeName = typeName;
            entity.TypeCode = typeCode;
            entity.Description = dto.Description?.Trim();
            entity.IsActive = dto.IsActive;
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = GetCurrentUserId();

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(entity);
        }

        public async Task<bool> UpdateStatusAsync(
            int id,
            bool isActive,
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetCurrentTenantId();

            var entity = await _context.DocumentTypes
                .FirstOrDefaultAsync(
                    x => x.DocumentTypeId == id &&
                         x.TenantId == tenantId &&
                         !x.IsDeleted ,
                    cancellationToken);

            if (entity == null)
                return false;

            entity.IsActive = isActive;
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = GetCurrentUserId();

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetCurrentTenantId();

            var entity = await _context.DocumentTypes
                .FirstOrDefaultAsync(
                    x => x.DocumentTypeId == id &&
                         x.TenantId == tenantId &&
                         !x.IsDeleted ,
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
    }
}
