using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Infrastructure.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _environment;

        private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB

        public DocumentService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment environment)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _environment = environment;
        }

        // GET ALL
        public async Task<List<DocumentResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var entities = await GetDocuments()
                .AsNoTracking()
                .OrderByDescending(x => x.DocumentId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // GET BY ID
        public async Task<DocumentResponseDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken = default)
        {
            var entity = await GetDocuments()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.DocumentId == id,
                    cancellationToken);

            return entity == null ? null : MapToResponse(entity);
        }

        // CREATE / PDF UPLOAD
        public async Task<DocumentResponseDto> CreateAsync(
            DocumentCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var tenantId = GetCurrentTenantId();
            var userId = GetCurrentUserId();

            if (dto.DocumentFolderId <= 0 || dto.ClientId <= 0)
                throw new InvalidOperationException(
                    "Valid FolderId and ClientId are required.");

            if (dto.FilePath == null || dto.FilePath.Length == 0)
                throw new InvalidOperationException(
                    "Please select a PDF file.");

            if (dto.FilePath.Length > MaxFileSize)
                throw new InvalidOperationException(
                    "Maximum file size allowed is 10 MB.");

            var originalFileName = Path.GetFileName(dto.FilePath.FileName);

            if (string.IsNullOrWhiteSpace(originalFileName))
                throw new InvalidOperationException(
                    "Invalid file name.");

            if (!string.Equals(
                Path.GetExtension(originalFileName),
                ".pdf",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Only PDF files are allowed.");
            }

            // VALIDATE FOLDER FOR CURRENT TENANT AND CLIENT
            var folderExists = await _context.Set<DocumentFolder>()
                .AnyAsync(
                    x => x.DocumentFolderId == dto.DocumentFolderId &&
                         x.TenantId == tenantId &&
                         x.ClientId == dto.ClientId &&
                         x.IsActive &&
                         !x.IsDeleted,
                    cancellationToken);

            if (!folderExists)
            {
                throw new InvalidOperationException(
                    "Document folder not found for this client.");
            }

            // CHECK PDF FILE SIGNATURE
            await using (var checkStream = dto.FilePath.OpenReadStream())
            {
                var signature = new byte[5];
                var bytesRead = await checkStream.ReadAsync(
                    signature, 0, signature.Length, cancellationToken);

                var isPdf = bytesRead == 5 &&
                    signature[0] == 0x25 &&
                    signature[1] == 0x50 &&
                    signature[2] == 0x44 &&
                    signature[3] == 0x46 &&
                    signature[4] == 0x2D;

                if (!isPdf)
                    throw new InvalidOperationException(
                        "The selected file is not a valid PDF.");
            }

            // PRIVATE STORAGE LOCATION (OUTSIDE WWWROOT)
            //var storageFolder = Path.Combine(
            //    _environment.ContentRootPath,
            //    "PrivateDocuments",
            //    tenantId.ToString(),
            //    dto.ClientId.ToString());
            var storageFolder = Path.Combine(
                 _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"),
                 "Documents",
                 tenantId.ToString(),
                 dto.ClientId.ToString());


            Directory.CreateDirectory(storageFolder);

            // GENERATE UNIQUE FILE NAME
            var storedFileName = $"{Guid.NewGuid():N}.pdf";

            var fullFilePath = Path.Combine(
                storageFolder,
                storedFileName);

            // RELATIVE PATH FOR DATABASE
            var relativeFilePath = Path.Combine(
                "PrivateDocuments",
                tenantId.ToString(),
                dto.ClientId.ToString(),
                storedFileName
            ).Replace("\\", "/");

            try
            {
                // SAVE ACTUAL PDF FILE
                await using (var fileStream = new FileStream(
                    fullFilePath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None))
                {
                    await dto.FilePath.CopyToAsync(
                        fileStream,
                        cancellationToken);
                }

                var entity = new Document
                {
                    TenantId = tenantId,
                    DocumentFolderId = dto.DocumentFolderId,
                    ClientId = dto.ClientId,
                    DocumentTypeId = dto.DocumentTypeId,

                    FileName = originalFileName,
                    FilePath = relativeFilePath,
                    MimeType = "application/pdf",
                    SizeKb = (int)Math.Ceiling(
                        dto.FilePath.Length / 1024.0),

                    FinancialYearId = dto.FinancialYearId,
                    Status = dto.Status,

                    UploadedBy = userId,

                    DeletedAt = null,
                    IsActive = dto.IsActive,
                    IsDeleted = false,

                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                _context.Set<Document>().Add(entity);

                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(entity);
            }
            catch
            {
                // IF DATABASE SAVE FAILS, REMOVE UPLOADED FILE
                if (File.Exists(fullFilePath))
                    File.Delete(fullFilePath);

                throw;
            }
        }

        // UPDATE
        // UPDATE DOCUMENT
        //public async Task<DocumentResponseDto?> UpdateAsync(
        //    long id,
        //    DocumentUpdateDto dto,
        //    CancellationToken cancellationToken = default)
        //{
        //    ArgumentNullException.ThrowIfNull(dto);

        //    var tenantId = GetCurrentTenantId();
        //    var userId = GetCurrentUserId();
        //    var updatedAt = DateTime.UtcNow;

        //    var entity = await GetDocuments()
        //        .FirstOrDefaultAsync(
        //            x => x.DocumentId == id,
        //            cancellationToken);

        //    if (entity == null)
        //        return null;

        //    if (dto.DocumentFolderId <= 0 || dto.ClientId <= 0)
        //        throw new InvalidOperationException(
        //            "Valid FolderId and ClientId are required.");

        //    // VALIDATE FOLDER
        //    var folderExists = await _context.Set<DocumentFolder>()
        //        .AnyAsync(
        //            x => x.DocumentFolderId == dto.DocumentFolderId &&
        //                 x.TenantId == tenantId &&
        //                 x.ClientId == dto.ClientId &&
        //                 x.IsActive &&
        //                 !x.IsDeleted,
        //            cancellationToken);

        //    if (!folderExists)
        //        throw new InvalidOperationException(
        //            "Document folder not found for this client.");

        //    string? newFullFilePath = null;
        //    string? oldFullFilePath = null;

        //    // IF NEW PDF IS SELECTED
        //    if (dto.FilePath != null && dto.FilePath.Length > 0)
        //    {
        //        if (dto.FilePath.Length > MaxFileSize)
        //            throw new InvalidOperationException(
        //                "Maximum file size allowed is 10 MB.");

        //        var originalFileName =
        //            Path.GetFileName(dto.FilePath.FileName);

        //        if (string.IsNullOrWhiteSpace(originalFileName))
        //            throw new InvalidOperationException(
        //                "Invalid file name.");

        //        if (!string.Equals(
        //            Path.GetExtension(originalFileName),
        //            ".pdf",
        //            StringComparison.OrdinalIgnoreCase))
        //        {
        //            throw new InvalidOperationException(
        //                "Only PDF files are allowed.");
        //        }

        //        // CHECK PDF SIGNATURE
        //        await using (var checkStream =
        //            dto.FilePath.OpenReadStream())
        //        {
        //            var signature = new byte[5];

        //            var bytesRead = await checkStream.ReadAsync(
        //                signature, 0, signature.Length, cancellationToken);

        //            var isPdf =
        //                bytesRead == 5 &&
        //                signature[0] == 0x25 &&
        //                signature[1] == 0x50 &&
        //                signature[2] == 0x44 &&
        //                signature[3] == 0x46 &&
        //                signature[4] == 0x2D;

        //            if (!isPdf)
        //                throw new InvalidOperationException(
        //                    "The selected file is not a valid PDF.");
        //        }

        //        // PRIVATE STORAGE
        //        var storageFolder = Path.Combine(
        //            _environment.ContentRootPath,
        //            "PrivateDocuments",
        //            tenantId.ToString(),
        //            dto.ClientId.ToString());

        //        Directory.CreateDirectory(storageFolder);

        //        var storedFileName = $"{Guid.NewGuid():N}.pdf";

        //        newFullFilePath = Path.Combine(
        //            storageFolder,
        //            storedFileName);

        //        var newRelativeFilePath = Path.Combine(
        //            "PrivateDocuments",
        //            tenantId.ToString(),
        //            dto.ClientId.ToString(),
        //            storedFileName
        //        ).Replace("\\", "/");

        //        // SAVE NEW FILE
        //        await using (var fileStream = new FileStream(
        //            newFullFilePath,
        //            FileMode.CreateNew,
        //            FileAccess.Write,
        //            FileShare.None))
        //        {
        //            await dto.FilePath.CopyToAsync(
        //                fileStream,
        //                cancellationToken);
        //        }

        //        // OLD FILE PATH
        //        var oldRelativePath = entity.FilePath;

        //        if (!string.IsNullOrWhiteSpace(oldRelativePath))
        //        {
        //            var normalizedPath = oldRelativePath.Replace(
        //                "/", Path.DirectorySeparatorChar.ToString());

        //            oldFullFilePath = Path.GetFullPath(
        //                Path.Combine(
        //                    _environment.ContentRootPath,
        //                    normalizedPath));

        //            var privateRoot = Path.GetFullPath(
        //                Path.Combine(
        //                    _environment.ContentRootPath,
        //                    "PrivateDocuments")) +
        //                Path.DirectorySeparatorChar;

        //            // Ensure old file belongs to private storage
        //            if (!oldFullFilePath.StartsWith(
        //                privateRoot,
        //                StringComparison.OrdinalIgnoreCase))
        //            {
        //                oldFullFilePath = null;
        //            }
        //        }

        //        entity.FileName = originalFileName;
        //        entity.FilePath = newRelativeFilePath;
        //        entity.MimeType = "application/pdf";
        //        entity.SizeKb = (int)Math.Ceiling(
        //            dto.FilePath.Length / 1024.0);
        //    }

        //    // UPDATE OTHER DETAILS
        //    entity.DocumentFolderId = dto.DocumentFolderId;
        //    entity.ClientId = dto.ClientId;
        //    entity.DocumentTypeId = dto.DocumentTypeId;

        //    if (dto.FilePath == null)
        //    {
        //        // Keep existing file details when no new file is uploaded.
        //        if (!string.IsNullOrWhiteSpace(dto.FileName))
        //            entity.FileName = dto.FileName.Trim();
        //    }

        //    entity.FinancialYearId = dto.FinancialYearId;
        //    entity.Status = dto.Status;
        //    entity.IsActive = dto.IsActive;

        //    entity.UpdatedAt = updatedAt;
        //    entity.UpdatedBy = userId;

        //    try
        //    {
        //        await _context.SaveChangesAsync(cancellationToken);

        //        // DELETE OLD FILE ONLY AFTER DATABASE SAVE SUCCEEDS
        //        if (!string.IsNullOrWhiteSpace(oldFullFilePath) &&
        //            File.Exists(oldFullFilePath) &&
        //            !string.Equals(
        //                oldFullFilePath,
        //                newFullFilePath,
        //                StringComparison.OrdinalIgnoreCase))
        //        {
        //            File.Delete(oldFullFilePath);
        //        }

        //        return MapToResponse(entity);
        //    }
        //    catch
        //    {
        //        // REMOVE NEW FILE IF DATABASE UPDATE FAILS
        //        if (!string.IsNullOrWhiteSpace(newFullFilePath) &&
        //            File.Exists(newFullFilePath))
        //        {
        //            File.Delete(newFullFilePath);
        //        }

        //        throw;
        //    }
        //}

        // UPDATE DOCUMENT
        public async Task<DocumentResponseDto?> UpdateAsync(
            long id,
            DocumentUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var tenantId = GetCurrentTenantId();
            var userId = GetCurrentUserId();
            var updatedAt = DateTime.UtcNow;

            var entity = await GetDocuments()
                .FirstOrDefaultAsync(
                    x => x.DocumentId == id,
                    cancellationToken);

            if (entity == null)
                return null;

            if (dto.DocumentFolderId <= 0 || dto.ClientId <= 0)
                throw new InvalidOperationException(
                    "Valid DocumentFolderId and ClientId are required.");

            // VALIDATE FOLDER
            var folderExists = await _context.Set<DocumentFolder>()
                .AnyAsync(
                    x => x.DocumentFolderId == dto.DocumentFolderId &&
                         x.TenantId == tenantId &&
                         x.ClientId == dto.ClientId &&
                         x.IsActive &&
                         !x.IsDeleted,
                    cancellationToken);

            if (!folderExists)
                throw new InvalidOperationException(
                    "Document folder not found for this client.");

            string? newFullFilePath = null;

            try
            {
                // UPLOAD NEW PDF ONLY IF PROVIDED
                if (dto.FilePath != null && dto.FilePath.Length > 0)
                {
                    if (dto.FilePath.Length > MaxFileSize)
                        throw new InvalidOperationException(
                            "Maximum file size allowed is 10 MB.");

                    var originalFileName =
                        Path.GetFileName(dto.FilePath.FileName);

                    if (string.IsNullOrWhiteSpace(originalFileName))
                        throw new InvalidOperationException(
                            "Invalid file name.");

                    if (!string.Equals(
                        Path.GetExtension(originalFileName),
                        ".pdf",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            "Only PDF files are allowed.");
                    }

                    // CHECK PDF SIGNATURE
                    await using (var checkStream = dto.FilePath.OpenReadStream())
                    {
                        var signature = new byte[5];

                        var bytesRead = await checkStream.ReadAsync(
                            signature, 0, signature.Length, cancellationToken);

                        var isPdf =
                            bytesRead == 5 &&
                            signature[0] == 0x25 &&
                            signature[1] == 0x50 &&
                            signature[2] == 0x44 &&
                            signature[3] == 0x46 &&
                            signature[4] == 0x2D;

                        if (!isPdf)
                            throw new InvalidOperationException(
                                "The selected file is not a valid PDF.");
                    }

                    // WWWROOT DOCUMENT STORAGE
                    var webRoot = _environment.WebRootPath;

                    if (string.IsNullOrWhiteSpace(webRoot))
                    {
                        webRoot = Path.Combine(
                            _environment.ContentRootPath,
                            "wwwroot");
                    }

                    var storageFolder = Path.Combine(
                        webRoot,
                        "Documents",
                        tenantId.ToString(),
                        dto.ClientId.ToString());

                    Directory.CreateDirectory(storageFolder);

                    var storedFileName = $"{Guid.NewGuid():N}.pdf";

                    newFullFilePath = Path.Combine(
                        storageFolder,
                        storedFileName);

                    // SAVE NEW PDF
                    await using (var fileStream = new FileStream(
                        newFullFilePath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None))
                    {
                        await dto.FilePath.CopyToAsync(
                            fileStream,
                            cancellationToken);
                    }

                    // SAVE RELATIVE PATH IN DATABASE
                    var relativeFilePath = Path.Combine(
                        "Documents",
                        tenantId.ToString(),
                        dto.ClientId.ToString(),
                        storedFileName
                    ).Replace("\\", "/");

                    entity.FileName = originalFileName;
                    entity.FilePath = relativeFilePath;
                    entity.MimeType = "application/pdf";
                    entity.SizeKb = (int)Math.Ceiling(
                        dto.FilePath.Length / 1024.0);
                }
                else
                {
                    // NO NEW PDF: KEEP EXISTING FILE
                    if (!string.IsNullOrWhiteSpace(dto.FileName))
                        entity.FileName = dto.FileName.Trim();
                }

                // UPDATE OTHER DETAILS
                entity.DocumentFolderId = dto.DocumentFolderId;
                entity.ClientId = dto.ClientId;
                entity.DocumentTypeId = dto.DocumentTypeId;
                entity.FinancialYearId = dto.FinancialYearId;
                entity.Status = dto.Status;
                entity.IsActive = dto.IsActive;

                entity.UpdatedAt = updatedAt;
                entity.UpdatedBy = userId;

                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(entity);
            }
            catch
            {
                // IF DATABASE UPDATE FAILS, REMOVE NEWLY UPLOADED FILE
                if (!string.IsNullOrWhiteSpace(newFullFilePath) &&
                    File.Exists(newFullFilePath))
                {
                    File.Delete(newFullFilePath);
                }

                throw;
            }
        }
        // UPDATE STATUS
        public async Task<bool> UpdateStatusAsync(
            long id,
            bool isActive,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();
            var updatedAt = DateTime.UtcNow;

            var affectedRows = await GetDocuments()
                .Where(x => x.DocumentId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsActive, isActive)
                    .SetProperty(x => x.UpdatedAt, updatedAt)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            return affectedRows > 0;
        }

        // SOFT DELETE
        public async Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();
            var deletedAt = DateTime.UtcNow;

            var affectedRows = await GetDocuments()
                .Where(x => x.DocumentId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsDeleted, true)
                    .SetProperty(x => x.IsActive, false)
                    .SetProperty(x => x.DeletedAt, deletedAt)
                    .SetProperty(x => x.UpdatedAt, deletedAt)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            return affectedRows > 0;
        }

        // GET BY CLIENT
        public async Task<List<DocumentResponseDto>> GetByClientAsync(
            long clientId,
            CancellationToken cancellationToken = default)
        {
            var entities = await GetDocuments()
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .OrderByDescending(x => x.DocumentId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // GET DOCUMENTS
        private IQueryable<Document> GetDocuments()
        {
            return _context.Set<Document>()
                .Where(x =>
                    x.TenantId == GetCurrentTenantId() &&
                    !x.IsDeleted);
        }

        // GET CURRENT TENANT ID
        private int GetCurrentTenantId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var claim = user?.FindFirst("TenantId")?.Value;

            if (user?.Identity?.IsAuthenticated != true ||
                !int.TryParse(claim, out var tenantId) ||
                tenantId <= 0)
            {
                throw new UnauthorizedAccessException(
                    "A valid TenantId claim is required.");
            }

            return tenantId;
        }

        // GET CURRENT USER ID
        private string GetCurrentUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;

            return user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user?.FindFirst("sub")?.Value
                ?? throw new UnauthorizedAccessException(
                    "The authenticated user ID is missing.");
        }

        // RESPONSE MAPPING
        private static DocumentResponseDto MapToResponse(
            Document entity)
        {
            return new DocumentResponseDto
            {
                DocumentId = entity.DocumentId,

                TenantId = entity.TenantId,
                DocumentFolderId = entity.DocumentFolderId,
                ClientId = entity.ClientId,
                DocumentTypeId = entity.DocumentTypeId,

                FileName = entity.FileName,
                FilePath = entity.FilePath,
                MimeType = entity.MimeType,
                SizeKb = entity.SizeKb,

                FinancialYearId = entity.FinancialYearId,
                Status = entity.Status,

                UploadedBy = entity.UploadedBy,
                DeletedAt = entity.DeletedAt,

                IsActive = entity.IsActive,
                IsDeleted = entity.IsDeleted,

                CreatedAt = entity.CreatedAt,
                CreatedBy = entity.CreatedBy,

                UpdatedAt = entity.UpdatedAt,
                UpdatedBy = entity.UpdatedBy
            };
        }
    }
}