using ArthaNiti.Application.DTOs.GSTAttachments;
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
    public class GSTAttachmentService : IGSTAttachmentService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<GSTAttachmentService> _logger;

        private const long MaxFileSize = 10 * 1024 * 1024;

        private static readonly string[] AllowedExtensions =
        {
            ".pdf", ".jpg", ".jpeg", ".png"
        };

        public GSTAttachmentService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment environment,
            ILogger<GSTAttachmentService> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _environment = environment;
            _logger = logger;
        }

        // GET ALL
        public async Task<List<GSTAttachmentResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var entities = await GetAttachments()
                .AsNoTracking()
                .OrderByDescending(x => x.GSTAttachmentId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // GET BY ID
        public async Task<GSTAttachmentResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var entity = await GetAttachments()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.GSTAttachmentId == id,
                    cancellationToken);

            return entity == null ? null : MapToResponse(entity);
        }

        // CREATE / FILE UPLOAD
        public async Task<GSTAttachmentResponseDto> CreateAsync(
            GSTAttachmentCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var tenantId = GetCurrentTenantId();
            var userId = GetCurrentUserId();

            ValidateAttachmentDetails(
                dto.ClientId,
                dto.ReferenceType,
                dto.ReferenceId);

            if (dto.Attachment == null || dto.Attachment.Length == 0)
                throw new InvalidOperationException(
                    "Please select an attachment.");

            ValidateFile(dto.Attachment);

            var (fullPath, relativePath) =
                GetNewPrivateFileLocation(
                    tenantId,
                    dto.ClientId,
                    dto.Attachment.FileName);

            try
            {
                await SaveFileAsync(
                    dto.Attachment,
                    fullPath,
                    cancellationToken);

                var now = DateTime.UtcNow;

                var entity = new GSTAttachment
                {
                    TenantId = tenantId,
                    ClientId = dto.ClientId,
                    ReferenceType = dto.ReferenceType.Trim(),
                    ReferenceId = dto.ReferenceId,
                    DocumentType = dto.DocumentType?.Trim(),

                    FileName = Path.GetFileName(dto.Attachment.FileName),
                    FilePath = relativePath,
                    FileSize = dto.Attachment.Length,
                    ContentType = GetContentType(dto.Attachment.FileName),

                    UploadedBy = userId,
                    UploadedAt = now,

                    IsActive = dto.IsActive,
                    IsDeleted = false,

                    CreatedAt = now,
                    CreatedBy = userId
                };

                _context.Set<GSTAttachment>().Add(entity);

                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(entity);
            }
            catch
            {
                TryDeleteFile(fullPath, "failed attachment creation");
                throw;
            }
        }

        // UPDATE / REPLACE FILE
        public async Task<GSTAttachmentResponseDto?> UpdateAsync(
            int id,
            GSTAttachmentUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var tenantId = GetCurrentTenantId();
            var userId = GetCurrentUserId();

            var entity = await GetAttachments()
                .FirstOrDefaultAsync(
                    x => x.GSTAttachmentId == id,
                    cancellationToken);

            if (entity == null)
                return null;

            ValidateAttachmentDetails(
                dto.ClientId,
                dto.ReferenceType,
                dto.ReferenceId);

            if (dto.ClientId != entity.ClientId &&
                (dto.Attachment == null || dto.Attachment.Length == 0))
            {
                throw new InvalidOperationException(
                    "Upload a replacement attachment when changing the client.");
            }

            var oldFullPath = ResolveFilePath(entity);
            string? newFullPath = null;

            try
            {
                if (dto.Attachment != null &&
                    dto.Attachment.Length > 0)
                {
                    ValidateFile(dto.Attachment);

                    var location = GetNewPrivateFileLocation(
                        tenantId,
                        dto.ClientId,
                        dto.Attachment.FileName);

                    newFullPath = location.FullPath;

                    await SaveFileAsync(
                        dto.Attachment,
                        newFullPath,
                        cancellationToken);

                    entity.FileName =
                        Path.GetFileName(dto.Attachment.FileName);

                    entity.FilePath = location.RelativePath;
                    entity.FileSize = dto.Attachment.Length;
                    entity.ContentType =
                        GetContentType(dto.Attachment.FileName);

                    entity.UploadedBy = userId;
                    entity.UploadedAt = DateTime.UtcNow;
                }

                entity.ClientId = dto.ClientId;
                entity.ReferenceType = dto.ReferenceType.Trim();
                entity.ReferenceId = dto.ReferenceId;
                entity.DocumentType = dto.DocumentType?.Trim();
                entity.IsActive = dto.IsActive;

                entity.UpdatedAt = DateTime.UtcNow;
                entity.UpdatedBy = userId;

                await _context.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                if (newFullPath != null)
                    TryDeleteFile(newFullPath, "failed attachment update");

                throw;
            }

            // Delete old file only after DB save succeeds.
            if (newFullPath != null &&
                oldFullPath != null &&
                !string.Equals(
                    oldFullPath,
                    newFullPath,
                    PathComparison))
            {
                TryDeleteFile(oldFullPath, "replaced attachment");
            }

            return MapToResponse(entity);
        }

        // SOFT DELETE
        public async Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();
            var now = DateTime.UtcNow;

            var affectedRows = await GetAttachments()
                .Where(x => x.GSTAttachmentId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsDeleted, true)
                    .SetProperty(x => x.IsActive, false)
                    .SetProperty(x => x.UpdatedAt, now)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            // Keep physical file for soft-deleted records.
            return affectedRows > 0;
        }

        // GET BY CLIENT
        public async Task<List<GSTAttachmentResponseDto>> GetByClientAsync(
            int clientId,
            CancellationToken cancellationToken = default)
        {
            var entities = await GetAttachments()
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .OrderByDescending(x => x.GSTAttachmentId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // DOWNLOAD FILE
        public async Task<(Stream Content, string FileName)?> GetFileAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var entity = await GetAttachments()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.GSTAttachmentId == id,
                    cancellationToken);

            if (entity == null)
                return null;

            var physicalPath = ResolveFilePath(entity);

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

        // FILE VALIDATION
        private static void ValidateFile(IFormFile file)
        {
            if (file.Length <= 0)
                throw new InvalidOperationException(
                    "Empty files are not allowed.");

            if (file.Length > MaxFileSize)
                throw new InvalidOperationException(
                    "Maximum file size allowed is 10 MB.");

            var fileName = Path.GetFileName(file.FileName);
            var extension = Path.GetExtension(fileName);

            if (string.IsNullOrWhiteSpace(fileName) ||
                !AllowedExtensions.Contains(
                    extension,
                    StringComparer.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Only PDF, JPG, JPEG and PNG files are allowed.");
            }
        }

        // CHECK FILE SIGNATURE
        private static async Task ValidateFileSignatureAsync(
            IFormFile file,
            CancellationToken cancellationToken)
        {
            var extension =
                Path.GetExtension(file.FileName).ToLowerInvariant();

            var signature = new byte[8];

            await using var stream = file.OpenReadStream();

            var bytesRead = await stream.ReadAsync(
                signature,
                0,
                signature.Length,
                cancellationToken);

            var isValid = extension switch
            {
                ".pdf" => bytesRead >= 5 &&
                    signature[0] == 0x25 &&
                    signature[1] == 0x50 &&
                    signature[2] == 0x44 &&
                    signature[3] == 0x46 &&
                    signature[4] == 0x2D,

                ".jpg" or ".jpeg" => bytesRead >= 3 &&
                    signature[0] == 0xFF &&
                    signature[1] == 0xD8 &&
                    signature[2] == 0xFF,

                ".png" => bytesRead >= 8 &&
                    signature[0] == 0x89 &&
                    signature[1] == 0x50 &&
                    signature[2] == 0x4E &&
                    signature[3] == 0x47 &&
                    signature[4] == 0x0D &&
                    signature[5] == 0x0A &&
                    signature[6] == 0x1A &&
                    signature[7] == 0x0A,

                _ => false
            };

            if (!isValid)
                throw new InvalidOperationException(
                    "Invalid file content. The uploaded file is not valid.");
        }

        // SAVE FILE
        private static async Task SaveFileAsync(
            IFormFile file,
            string fullPath,
            CancellationToken cancellationToken)
        {
            await ValidateFileSignatureAsync(file, cancellationToken);

            await using var fileStream = new FileStream(
                fullPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                81920,
                FileOptions.Asynchronous);

            await file.CopyToAsync(fileStream, cancellationToken);
        }

        // GENERATE PRIVATE FILE LOCATION
        private (string FullPath, string RelativePath)
            GetNewPrivateFileLocation(
                int tenantId,
                int clientId,
                string originalFileName)
        {
            var extension = Path.GetExtension(
                Path.GetFileName(originalFileName)).ToLowerInvariant();

            var storageRoot = GetPrivateStorageRoot();

            var tenantSegment = tenantId.ToString();
            var clientSegment = clientId.ToString();

            var folder = Path.GetFullPath(Path.Combine(
                storageRoot,
                tenantSegment,
                clientSegment));

            if (!IsPathInside(storageRoot, folder))
                throw new InvalidOperationException(
                    "Invalid attachment storage path.");

            Directory.CreateDirectory(folder);

            var storedFileName = $"{Guid.NewGuid():N}{extension}";

            var fullPath = Path.GetFullPath(
                Path.Combine(folder, storedFileName));

            if (!IsPathInside(storageRoot, fullPath))
                throw new InvalidOperationException(
                    "Invalid attachment storage path.");

            var relativePath = string.Join(
                "/",
                "PrivateGSTAttachments",
                tenantSegment,
                clientSegment,
                storedFileName);

            return (fullPath, relativePath);
        }

        // RESOLVE STORED FILE
        private string? ResolveFilePath(GSTAttachment entity)
        {
            if (string.IsNullOrWhiteSpace(entity.FilePath))
                return null;

            try
            {
                var segments = entity.FilePath.Split(
                    new[] { '/', '\\' },
                    StringSplitOptions.RemoveEmptyEntries);

                if (segments.Length != 4 ||
                    !string.Equals(
                        segments[0],
                        "PrivateGSTAttachments",
                        StringComparison.OrdinalIgnoreCase) ||
                    segments[1] != entity.TenantId.ToString() ||
                    segments[2] != entity.ClientId.ToString() ||
                    Path.GetFileName(segments[3]) != segments[3])
                {
                    return null;
                }

                var root = GetPrivateStorageRoot();

                var fullPath = Path.GetFullPath(Path.Combine(
                    root,
                    segments[1],
                    segments[2],
                    segments[3]));

                if (!IsPathInside(root, fullPath) ||
                    !File.Exists(fullPath))
                    return null;

                return fullPath;
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is NotSupportedException ||
                ex is PathTooLongException)
            {
                _logger.LogWarning(
                    ex,
                    "Invalid GST attachment path for ID {AttachmentId}.",
                    entity.GSTAttachmentId);

                return null;
            }
        }

        // PRIVATE STORAGE ROOT
        private string GetPrivateStorageRoot()
        {
            var contentRoot =
                Path.GetFullPath(_environment.ContentRootPath);

            var privateRoot = Path.GetFullPath(
                Path.Combine(contentRoot, "PrivateGSTAttachments"));

            var webRoot = Path.GetFullPath(
                string.IsNullOrWhiteSpace(_environment.WebRootPath)
                    ? Path.Combine(contentRoot, "wwwroot")
                    : _environment.WebRootPath);

            if (string.Equals(
                    webRoot,
                    privateRoot,
                    PathComparison) ||
                IsPathInside(webRoot, privateRoot))
            {
                throw new InvalidOperationException(
                    "GST attachment storage must be outside the web root.");
            }

            return privateRoot;
        }

        // PATH SECURITY
        private static bool IsPathInside(string root, string path)
        {
            var normalizedRoot = Path.GetFullPath(root)
                .TrimEnd(
                    Path.DirectorySeparatorChar,
                    Path.AltDirectorySeparatorChar);

            var normalizedPath = Path.GetFullPath(path);

            return normalizedPath.StartsWith(
                normalizedRoot + Path.DirectorySeparatorChar,
                PathComparison);
        }

        private static StringComparison PathComparison =>
            OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;

        // CONTENT TYPE
        private static string GetContentType(string fileName)
        {
            return Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".pdf" => "application/pdf",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
        }

        private static string GetSafeFileName(string? fileName)
        {
            var normalized = (fileName ?? string.Empty)
                .Replace('\\', '/');

            var safeName = Path.GetFileName(normalized);

            var result = new string(
                safeName.Where(c => !char.IsControl(c)).ToArray());

            return string.IsNullOrWhiteSpace(result)
                ? "attachment"
                : result;
        }

        // BASIC INPUT VALIDATION
        private static void ValidateAttachmentDetails(
            int clientId,
            string referenceType,
            int referenceId)
        {
            if (clientId <= 0)
                throw new InvalidOperationException(
                    "Valid ClientId is required.");

            if (referenceId <= 0)
                throw new InvalidOperationException(
                    "Valid ReferenceId is required.");

            if (string.IsNullOrWhiteSpace(referenceType) ||
                referenceType.Trim().Length > 50)
            {
                throw new InvalidOperationException(
                    "Valid ReferenceType is required.");
            }
        }

        // CLEANUP FILE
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
                    "Unable to remove GST attachment after {Operation}.",
                    operation);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Unable to remove GST attachment after {Operation}.",
                    operation);
            }
        }

        // TENANT FILTER
        private IQueryable<GSTAttachment> GetAttachments()
        {
            return _context.Set<GSTAttachment>()
                .Where(x =>
                    x.TenantId == GetCurrentTenantId() &&
                    !x.IsDeleted);
        }

        // CURRENT TENANT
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

        // CURRENT USER
        private string GetCurrentUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;

            return user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user?.FindFirst("sub")?.Value
                ?? throw new UnauthorizedAccessException(
                    "The authenticated user ID is missing.");
        }

        // RESPONSE MAPPING
        private static GSTAttachmentResponseDto MapToResponse(
            GSTAttachment entity)
        {
            return new GSTAttachmentResponseDto
            {
                GSTAttachmentId = entity.GSTAttachmentId,
                TenantId = entity.TenantId,
                ClientId = entity.ClientId,
                ReferenceType = entity.ReferenceType,
                ReferenceId = entity.ReferenceId,
                DocumentType = entity.DocumentType,
                FileName = entity.FileName,
                FilePath = entity.FilePath,
                FileSize = entity.FileSize,
                ContentType = entity.ContentType,
                UploadedBy = entity.UploadedBy,
                UploadedAt = entity.UploadedAt,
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