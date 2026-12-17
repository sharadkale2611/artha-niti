using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<DocumentService> _logger;

        private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB

        public DocumentService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment environment,
            ILogger<DocumentService> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _environment = environment;
            _logger = logger;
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

        public async Task<List<DocumentResponseDto>> GetTrashAsync(
            CancellationToken cancellationToken = default)
        {
            var tenantId = GetCurrentTenantId();
            var entities = await _context.Set<Document>()
                .AsNoTracking()
                .Where(x => x.TenantId == tenantId && x.IsDeleted)
                .OrderByDescending(x => x.DeletedAt)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        public async Task<DocumentResponseDto?> RestoreAsync(
            long id,
            CancellationToken cancellationToken = default)
        {
            var tenantId = GetCurrentTenantId();
            var userId = GetCurrentUserId();
            var entity = await _context.Set<Document>()
                .FirstOrDefaultAsync(
                    x => x.DocumentId == id &&
                         x.TenantId == tenantId &&
                         x.IsDeleted,
                    cancellationToken);

            if (entity == null)
                return null;

            var folderAvailable = await _context.Set<DocumentFolder>()
                .AnyAsync(
                    x => x.DocumentFolderId == entity.DocumentFolderId &&
                         x.TenantId == tenantId &&
                         x.ClientId == entity.ClientId &&
                         x.IsActive &&
                         !x.IsDeleted,
                    cancellationToken);

            if (!folderAvailable)
                throw new InvalidOperationException(
                    "The document folder is unavailable.");

            if (ResolveDocumentFilePath(entity) == null)
                throw new InvalidOperationException(
                    "The document file is unavailable.");

            var now = DateTime.UtcNow;
            entity.IsDeleted = false;
            entity.IsActive = true;
            entity.DeletedAt = null;
            entity.UpdatedAt = now;
            entity.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);
            return MapToResponse(entity);
        }

        public async Task<(Stream Content, string FileName)?> GetFileAsync(
            long id,
            CancellationToken cancellationToken = default)
        {
            var entity = await GetDocuments()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.DocumentId == id,
                    cancellationToken);

            if (entity == null)
                return null;

            var physicalPath = ResolveDocumentFilePath(entity);
            if (physicalPath == null)
                return null;

            var stream = new FileStream(
                physicalPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                81920,
                FileOptions.Asynchronous | FileOptions.SequentialScan);

            return (stream, GetSafeFileName(entity.FileName));
        }

        public async Task<bool> CanManageTrashAsync(
            CancellationToken cancellationToken = default)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated != true)
                return false;

            if (user.IsInRole("SuperAdmin"))
                return true;

            var tenantClaim = user.FindFirst("TenantId")?.Value;
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user.FindFirst("sub")?.Value;

            if (!int.TryParse(tenantClaim, out var tenantId) ||
                tenantId <= 0 ||
                string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            var tenantUserId = await _context.TenantUsers
                .AsNoTracking()
                .Where(x => x.TenantId == tenantId &&
                            x.UserId == userId &&
                            x.IsActive &&
                            !x.IsDeleted)
                .Select(x => x.TenantUserId)
                .FirstOrDefaultAsync(cancellationToken);

            if (tenantUserId == 0)
                return false;

            if (user.IsInRole("Admin") || user.IsInRole("Manager"))
                return true;

            return await (
                from assignment in _context.TenantUser_Roles.AsNoTracking()
                join role in _context.TenantRoles.AsNoTracking()
                    on assignment.TenantRoleId equals role.TenantRoleId
                where assignment.TenantId == tenantId &&
                      assignment.TenantUserId == tenantUserId &&
                      assignment.IsActive &&
                      !assignment.IsDeleted &&
                      role.TenantId == tenantId &&
                      role.IsActive == true &&
                      role.IsDeleted == false &&
                      (role.Code == "ADMIN" || role.Code == "MANAGER")
                select assignment.TenantUserRoleId)
                .AnyAsync(cancellationToken);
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

            var (fullFilePath, relativeFilePath) =
                GetNewPrivateFileLocation(tenantId, dto.ClientId);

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
                TryDeleteFile(fullFilePath, "failed document creation");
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

            if (dto.ClientId != entity.ClientId &&
                (dto.FilePath == null || dto.FilePath.Length == 0))
            {
                throw new InvalidOperationException(
                    "Upload a replacement PDF when changing the client.");
            }

            var oldFullFilePath = ResolveDocumentFilePath(entity);
            string? newFullFilePath = null;

            try
            {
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

                    var (fullPath, relativePath) =
                        GetNewPrivateFileLocation(tenantId, dto.ClientId);
                    newFullFilePath = fullPath;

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

                    entity.FileName = originalFileName;
                    entity.FilePath = relativePath;
                    entity.MimeType = "application/pdf";
                    entity.SizeKb = (int)Math.Ceiling(
                        dto.FilePath.Length / 1024.0);
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(dto.FileName))
                        entity.FileName = dto.FileName.Trim();
                }

                entity.DocumentFolderId = dto.DocumentFolderId;
                entity.ClientId = dto.ClientId;
                entity.DocumentTypeId = dto.DocumentTypeId;
                entity.FinancialYearId = dto.FinancialYearId;
                entity.Status = dto.Status;
                entity.IsActive = dto.IsActive;

                entity.UpdatedAt = updatedAt;
                entity.UpdatedBy = userId;

                await _context.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                if (newFullFilePath != null)
                    TryDeleteFile(newFullFilePath, "failed document update");
                throw;
            }

            if (newFullFilePath != null &&
                oldFullFilePath != null &&
                !string.Equals(
                    oldFullFilePath,
                    newFullFilePath,
                    FileSystemPathComparison))
            {
                TryDeleteFile(oldFullFilePath, "replaced document file");
            }

            return MapToResponse(entity);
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

        private (string FullPath, string RelativePath) GetNewPrivateFileLocation(
            int tenantId,
            long clientId)
        {
            var storageRoot = GetPrivateStorageRoot();
            var tenantSegment = tenantId.ToString();
            var clientSegment = clientId.ToString();
            var storageFolder = Path.GetFullPath(Path.Combine(
                storageRoot,
                tenantSegment,
                clientSegment));

            if (!IsPathInside(storageRoot, storageFolder))
                throw new InvalidOperationException(
                    "Private document storage path is invalid.");

            Directory.CreateDirectory(storageFolder);

            var storedFileName = $"{Guid.NewGuid():N}.pdf";
            var fullPath = Path.GetFullPath(
                Path.Combine(storageFolder, storedFileName));

            if (!IsPathInside(storageRoot, fullPath))
                throw new InvalidOperationException(
                    "Private document storage path is invalid.");

            var relativePath = string.Join(
                "/",
                "PrivateDocuments",
                tenantSegment,
                clientSegment,
                storedFileName);

            return (fullPath, relativePath);
        }

        private string? ResolveDocumentFilePath(Document document)
        {
            if (string.IsNullOrWhiteSpace(document.FilePath))
                return null;

            var tenantSegment = document.TenantId.ToString();
            var clientSegment = document.ClientId.ToString();
            var storedPath = document.FilePath.Trim();
            var roots = GetAllowedDocumentRoots();

            try
            {
                if (Path.IsPathRooted(storedPath))
                {
                    var absolutePath = Path.GetFullPath(storedPath);
                    foreach (var root in roots)
                    {
                        if (!IsPathInside(root, absolutePath))
                            continue;

                        var relative = Path.GetRelativePath(root, absolutePath);
                        var parts = relative.Split(
                            new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar },
                            StringSplitOptions.RemoveEmptyEntries);

                        if (HasExpectedDocumentSegments(
                            parts, tenantSegment, clientSegment) &&
                            File.Exists(absolutePath))
                        {
                            return absolutePath;
                        }
                    }

                    return null;
                }

                var segments = storedPath.Split(
                    new[] { '/', '\\' },
                    StringSplitOptions.RemoveEmptyEntries);

                string[] relativeSegments;
                string[] candidateRoots;
                if (segments.Length == 4 &&
                    (string.Equals(segments[0], "PrivateDocuments", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(segments[0], "Documents", StringComparison.OrdinalIgnoreCase)))
                {
                    if (!string.Equals(segments[1], tenantSegment, StringComparison.Ordinal) ||
                        !string.Equals(segments[2], clientSegment, StringComparison.Ordinal))
                    {
                        return null;
                    }

                    relativeSegments = segments.Skip(1).ToArray();
                    candidateRoots = string.Equals(
                        segments[0], "PrivateDocuments",
                        StringComparison.OrdinalIgnoreCase)
                        ? roots
                        : roots.Where(IsLegacyDocumentsRoot).ToArray();
                }
                else if (segments.Length == 3 &&
                         string.Equals(segments[0], tenantSegment, StringComparison.Ordinal) &&
                         string.Equals(segments[1], clientSegment, StringComparison.Ordinal))
                {
                    relativeSegments = segments;
                    candidateRoots = roots;
                }
                else
                {
                    return null;
                }

                if (!IsSafePdfFileName(relativeSegments[2]))
                    return null;

                foreach (var root in candidateRoots)
                {
                    var fullPath = Path.GetFullPath(Path.Combine(
                        root,
                        relativeSegments[0],
                        relativeSegments[1],
                        relativeSegments[2]));

                    if (IsPathInside(root, fullPath) && File.Exists(fullPath))
                        return fullPath;
                }
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is NotSupportedException ||
                ex is PathTooLongException)
            {
                _logger.LogWarning(
                    "Ignoring invalid stored document path for document {DocumentId}.",
                    document.DocumentId);
            }

            return null;
        }

        private string[] GetAllowedDocumentRoots()
        {
            var contentRoot = Path.GetFullPath(_environment.ContentRootPath);
            var webRoot = Path.GetFullPath(
                string.IsNullOrWhiteSpace(_environment.WebRootPath)
                    ? Path.Combine(contentRoot, "wwwroot")
                    : _environment.WebRootPath);
            var privateRoot = GetPrivateStorageRoot();

            return new[]
                {
                    privateRoot,
                    Path.GetFullPath(Path.Combine(webRoot, "PrivateDocuments")),
                    Path.GetFullPath(Path.Combine(webRoot, "Documents")),
                    Path.GetFullPath(Path.Combine(contentRoot, "Documents"))
                }
                .Distinct(
                    OperatingSystem.IsWindows()
                        ? StringComparer.OrdinalIgnoreCase
                        : StringComparer.Ordinal)
                .ToArray();
        }

        private string GetPrivateStorageRoot()
        {
            var contentRoot = Path.GetFullPath(_environment.ContentRootPath);
            var privateRoot = Path.GetFullPath(
                Path.Combine(contentRoot, "PrivateDocuments"));
            var webRoot = Path.GetFullPath(
                string.IsNullOrWhiteSpace(_environment.WebRootPath)
                    ? Path.Combine(contentRoot, "wwwroot")
                    : _environment.WebRootPath);

            if (string.Equals(
                    webRoot,
                    privateRoot,
                    FileSystemPathComparison) ||
                IsPathInside(webRoot, privateRoot))
                throw new InvalidOperationException(
                    "Private document storage must be outside the web root.");

            return privateRoot;
        }

        private bool IsLegacyDocumentsRoot(string root)
        {
            var contentRoot = Path.GetFullPath(_environment.ContentRootPath);
            var webRoot = Path.GetFullPath(
                string.IsNullOrWhiteSpace(_environment.WebRootPath)
                    ? Path.Combine(contentRoot, "wwwroot")
                    : _environment.WebRootPath);

            return string.Equals(
                       root,
                       Path.GetFullPath(Path.Combine(webRoot, "Documents")),
                       FileSystemPathComparison) ||
                   string.Equals(
                       root,
                       Path.GetFullPath(Path.Combine(contentRoot, "Documents")),
                       FileSystemPathComparison);
        }

        private static bool HasExpectedDocumentSegments(
            string[] segments,
            string tenantSegment,
            string clientSegment)
        {
            return segments.Length == 3 &&
                   string.Equals(segments[0], tenantSegment, StringComparison.Ordinal) &&
                   string.Equals(segments[1], clientSegment, StringComparison.Ordinal) &&
                   IsSafePdfFileName(segments[2]);
        }

        private static bool IsSafePdfFileName(string fileName)
        {
            return !string.IsNullOrWhiteSpace(fileName) &&
                   !string.Equals(fileName, ".", StringComparison.Ordinal) &&
                   !string.Equals(fileName, "..", StringComparison.Ordinal) &&
                   string.Equals(
                       Path.GetFileName(fileName),
                       fileName,
                       StringComparison.Ordinal) &&
                   string.Equals(
                       Path.GetExtension(fileName),
                       ".pdf",
                       StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsPathInside(string root, string path)
        {
            var normalizedRoot = Path.GetFullPath(root)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            var normalizedPath = Path.GetFullPath(path);
            return normalizedPath.StartsWith(
                normalizedRoot + Path.DirectorySeparatorChar,
                FileSystemPathComparison);
        }

        private static string GetSafeFileName(string? fileName)
        {
            var normalizedName = (fileName ?? string.Empty).Replace('\\', '/');
            var safeName = Path.GetFileName(normalizedName);
            var safeCharacters = new string(
                safeName.Where(character => !char.IsControl(character)).ToArray());

            return string.IsNullOrWhiteSpace(safeCharacters) ||
                   !string.Equals(
                       Path.GetExtension(safeCharacters),
                       ".pdf",
                       StringComparison.OrdinalIgnoreCase)
                ? "document.pdf"
                : safeCharacters;
        }

        private static StringComparison FileSystemPathComparison =>
            OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;

        private void TryDeleteFile(string path, string operation)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch (IOException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Unable to remove document file after {Operation}.",
                    operation);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Unable to remove document file after {Operation}.",
                    operation);
            }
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