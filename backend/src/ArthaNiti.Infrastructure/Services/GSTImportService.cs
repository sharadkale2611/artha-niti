
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using ExcelDataReader;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Infrastructure.Services
{
    public class GSTImportService : IGSTImportService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<GSTImportService> _logger;

        private const long MaxFileSize = 10 * 1024 * 1024;

        private static readonly string[] AllowedExtensions =
        {
            ".pdf", ".xlsx", ".xls", ".csv"
        };

        public GSTImportService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment environment,
            ILogger<GSTImportService> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _environment = environment;
            _logger = logger;
        }

        // GET ALL
        public async Task<List<GSTImportResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var entities = await GetGSTImports()
                .AsNoTracking()
                .OrderByDescending(x => x.GSTImportId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // GET BY ID
        public async Task<GSTImportResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var entity = await GetGSTImports()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.GSTImportId == id,
                    cancellationToken);

            return entity == null ? null : MapToResponse(entity);
        }

        // CREATE / FILE UPLOAD
        public async Task<GSTImportResponseDto> CreateAsync(
            GSTImportCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var tenantId = GetCurrentTenantId();
            var userId = GetCurrentUserId();

            if (dto.FilePath == null || dto.FilePath.Length == 0)
                throw new InvalidOperationException("Please select a file.");

            ValidateImport(
                dto.ImportType,
                dto.FilePath.FileName,
                dto.TotalRecords,
                dto.SuccessRecords,
                dto.FailedRecords);

            var savedFile = await SaveFileAsync(
                dto.FilePath,
                tenantId,
                cancellationToken);

            try
            {
                var duplicate = await GetGSTImports()
                    .AnyAsync(
                        x => x.ClientId == dto.ClientId &&
                             x.FileHash == savedFile.hash,
                        cancellationToken);

                if (duplicate)
                    throw new InvalidOperationException(
                        "This file has already been imported.");

                var entity = new GSTImport
                {
                    TenantId = tenantId,
                    ClientId = dto.ClientId,
                    GSTRegistrationId = dto.GSTRegistrationId,

                    ImportType = dto.ImportType.Trim(),
                    ReturnPeriod = dto.ReturnPeriod,

                    FileName = Path.GetFileName(dto.FilePath.FileName),
                    FilePath = savedFile.path,
                    FileHash = savedFile.hash,

                    ImportedAt = DateTime.UtcNow,
                    ImportedBy = userId,

                    TotalRecords = dto.TotalRecords,
                    SuccessRecords = dto.SuccessRecords,
                    FailedRecords = dto.FailedRecords,

                    ImportStatus = dto.ImportStatus,
                    ErrorMessage = dto.ErrorMessage,

                    IsActive = dto.IsActive,
                    IsDeleted = false,

                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                _context.Set<GSTImport>().Add(entity);

                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "GST Import creation failed. TenantId: {TenantId}, ClientId: {ClientId}, GSTRegistrationId: {GSTRegistrationId}. InnerException: {InnerException}",
                    tenantId,
                    dto.ClientId,
                    dto.GSTRegistrationId,
                    ex.InnerException?.Message
                );

                TryDeleteFile(
                    GetSafeFullPath(savedFile.path),
                    "failed GST import creation"
                );

                throw;
            }
        }

        // UPDATE / REPLACE FILE
        public async Task<GSTImportResponseDto?> UpdateAsync(
            int id,
            GSTImportUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var tenantId = GetCurrentTenantId();
            var userId = GetCurrentUserId();

            var entity = await GetGSTImports()
                .FirstOrDefaultAsync(
                    x => x.GSTImportId == id,
                    cancellationToken);

            if (entity == null)
                return null;

            string? newPath = null;
            string? oldPath = entity.FilePath;

            if (dto.FilePath != null && dto.FilePath.Length > 0)
            {
                ValidateImport(
                    dto.ImportType,
                    dto.FilePath.FileName,
                    dto.TotalRecords,
                    dto.SuccessRecords,
                    dto.FailedRecords);
            }
            else
            {
                ValidateImport(
                    dto.ImportType,
                    entity.FileName,
                    dto.TotalRecords,
                    dto.SuccessRecords,
                    dto.FailedRecords);
            }

            if (dto.FilePath != null && dto.FilePath.Length > 0)
            {
                var savedFile = await SaveFileAsync(
                    dto.FilePath,
                    tenantId,
                    cancellationToken);

                newPath = savedFile.path;

                try
                {
                    var duplicate = await GetGSTImports()
                        .AnyAsync(
                            x => x.GSTImportId != id &&
                                 x.ClientId == dto.ClientId &&
                                 x.FileHash == savedFile.hash,
                            cancellationToken);

                    if (duplicate)
                        throw new InvalidOperationException(
                            "This file has already been imported.");

                    entity.FileName = Path.GetFileName(dto.FilePath.FileName);
                    entity.FilePath = savedFile.path;
                    entity.FileHash = savedFile.hash;

                    entity.ClientId = dto.ClientId;
                    entity.GSTRegistrationId = dto.GSTRegistrationId;
                    entity.ImportType = dto.ImportType.Trim();
                    entity.ReturnPeriod = dto.ReturnPeriod;

                    entity.TotalRecords = dto.TotalRecords;
                    entity.SuccessRecords = dto.SuccessRecords;
                    entity.FailedRecords = dto.FailedRecords;

                    entity.ImportStatus = dto.ImportStatus;
                    entity.ErrorMessage = dto.ErrorMessage;
                    entity.IsActive = dto.IsActive;

                    entity.UpdatedAt = DateTime.UtcNow;
                    entity.UpdatedBy = userId;

                    await _context.SaveChangesAsync(cancellationToken);
                }
                catch
                {
                    TryDeleteFile(
                        GetSafeFullPath(newPath),
                        "failed GST import update");

                    throw;
                }

                // Delete old file only after successful DB update
                if (!string.IsNullOrWhiteSpace(oldPath))
                {
                    TryDeleteFile(
                        GetSafeFullPath(oldPath),
                        "GST import file replacement");
                }
            }
            else
            {
                entity.ClientId = dto.ClientId;
                entity.GSTRegistrationId = dto.GSTRegistrationId;

                entity.ImportType = dto.ImportType.Trim();
                entity.ReturnPeriod = dto.ReturnPeriod;

                entity.TotalRecords = dto.TotalRecords;
                entity.SuccessRecords = dto.SuccessRecords;
                entity.FailedRecords = dto.FailedRecords;

                entity.ImportStatus = dto.ImportStatus;
                entity.ErrorMessage = dto.ErrorMessage;
                entity.IsActive = dto.IsActive;

                entity.UpdatedAt = DateTime.UtcNow;
                entity.UpdatedBy = userId;

                await _context.SaveChangesAsync(cancellationToken);
            }

            return MapToResponse(entity);
        }

        // DELETE / SOFT DELETE
        public async Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();
            var now = DateTime.UtcNow;

            var affectedRows = await GetGSTImports()
                .Where(x => x.GSTImportId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsDeleted, true)
                    .SetProperty(x => x.IsActive, false)
                    .SetProperty(x => x.UpdatedAt, now)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            // Physical file is retained for restore.
            return affectedRows > 0;
        }

        // GET BY CLIENT
        public async Task<List<GSTImportResponseDto>> GetByClientAsync(
            int clientId,
            CancellationToken cancellationToken = default)
        {
            var entities = await GetGSTImports()
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .OrderByDescending(x => x.GSTImportId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // GET TRASH
        public async Task<List<GSTImportResponseDto>> GetTrashAsync(
            CancellationToken cancellationToken = default)
        {
            var tenantId = GetCurrentTenantId();

            var entities = await _context.Set<GSTImport>()
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.IsDeleted)
                .OrderByDescending(x => x.UpdatedAt)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // RESTORE
        public async Task<GSTImportResponseDto?> RestoreAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var tenantId = GetCurrentTenantId();
            var userId = GetCurrentUserId();

            var entity = await _context.Set<GSTImport>()
                .FirstOrDefaultAsync(
                    x => x.GSTImportId == id &&
                         x.TenantId == tenantId &&
                         x.IsDeleted,
                    cancellationToken);

            if (entity == null)
                return null;

            entity.IsDeleted = false;
            entity.IsActive = true;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(entity);
        }

        // UPDATE STATUS
        public async Task<bool> UpdateStatusAsync(
            int id,
            bool isActive,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();

            var affectedRows = await GetGSTImports()
                .Where(x => x.GSTImportId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsActive, isActive)
                    .SetProperty(x => x.UpdatedAt, DateTime.UtcNow)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            return affectedRows > 0;
        }

        // GET FILE / PREVIEW / DOWNLOAD
        public async Task<(Stream Content, string FileName)?> GetFileAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var tenantId = GetCurrentTenantId();

            var gstImport = await GetGSTImports()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.GSTImportId == id,
                    cancellationToken);

            if (gstImport == null ||
                string.IsNullOrWhiteSpace(gstImport.FilePath))
                return null;

            var fullPath = GetSafeFullPath(gstImport.FilePath);

            if (!File.Exists(fullPath))
            {
                _logger.LogWarning(
                    "GST Import file not found for GSTImportId {Id}",
                    id);

                return null;
            }

            Stream fileStream = new FileStream(
                fullPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);

            return (fileStream, gstImport.FileName);
        }

        // GET TABULAR FILE DATA AS JSON
        public async Task<string?> GetDataAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var file = await GetFileAsync(id, cancellationToken);

            if (file == null)
                return null;

            using var content = file.Value.Content;
            var extension = Path.GetExtension(file.Value.FileName)
                .ToLowerInvariant();

            if (extension is not ".csv" and not ".xls" and not ".xlsx")
                throw new InvalidOperationException(
                    "Row data is available only for CSV, XLS and XLSX files.");

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            using var reader = ExcelReaderFactory.CreateReader(
                content,
                new ExcelReaderConfiguration
                {
                    FallbackEncoding = Encoding.GetEncoding(1252)
                });

            using var output = new MemoryStream();
            using (var jsonWriter = new Utf8JsonWriter(output))
            {
                jsonWriter.WriteStartArray();

                do
                {
                    jsonWriter.WriteStartObject();
                    jsonWriter.WriteString("sheetName", reader.Name);
                    jsonWriter.WritePropertyName("rows");
                    jsonWriter.WriteStartArray();

                    if (reader.Read())
                    {
                        var headers = new string[reader.FieldCount];
                        var usedHeaders = new HashSet<string>(
                            StringComparer.OrdinalIgnoreCase);

                        for (var column = 0; column < headers.Length; column++)
                        {
                            var header = Convert.ToString(reader.GetValue(column))?.Trim();
                            var baseHeader = string.IsNullOrEmpty(header)
                                ? $"Column{column + 1}"
                                : header;

                            var uniqueHeader = baseHeader;
                            var suffix = 2;

                            while (!usedHeaders.Add(uniqueHeader))
                                uniqueHeader = $"{baseHeader}_{suffix++}";

                            headers[column] = uniqueHeader;
                        }

                        while (reader.Read())
                        {
                            cancellationToken.ThrowIfCancellationRequested();

                            var row = new object?[headers.Length];
                            var hasData = false;

                            for (var column = 0; column < headers.Length; column++)
                            {
                                var value = reader.GetValue(column);
                                row[column] = value;
                                hasData |= value != null &&
                                    (value is not string text || !string.IsNullOrWhiteSpace(text));
                            }

                            if (!hasData)
                                continue;

                            jsonWriter.WriteStartObject();

                            for (var column = 0; column < headers.Length; column++)
                            {
                                jsonWriter.WritePropertyName(headers[column]);
                                WriteJsonValue(jsonWriter, row[column]);
                            }

                            jsonWriter.WriteEndObject();
                        }
                    }

                    jsonWriter.WriteEndArray();
                    jsonWriter.WriteEndObject();
                }
                while (reader.NextResult());

                jsonWriter.WriteEndArray();
            }

            return Encoding.UTF8.GetString(
                output.GetBuffer(),
                0,
                checked((int)output.Length));
        }

        private static void WriteJsonValue(
            Utf8JsonWriter writer,
            object? value)
        {
            switch (value)
            {
                case null:
                    writer.WriteNullValue();
                    break;
                case string text:
                    writer.WriteStringValue(text);
                    break;
                case DateTime dateTime:
                    writer.WriteStringValue(dateTime);
                    break;
                case DateTimeOffset dateTimeOffset:
                    writer.WriteStringValue(dateTimeOffset);
                    break;
                case bool boolean:
                    writer.WriteBooleanValue(boolean);
                    break;
                case byte byteValue:
                    writer.WriteNumberValue(byteValue);
                    break;
                case sbyte sbyteValue:
                    writer.WriteNumberValue(sbyteValue);
                    break;
                case short shortValue:
                    writer.WriteNumberValue(shortValue);
                    break;
                case ushort ushortValue:
                    writer.WriteNumberValue(ushortValue);
                    break;
                case int intValue:
                    writer.WriteNumberValue(intValue);
                    break;
                case uint uintValue:
                    writer.WriteNumberValue(uintValue);
                    break;
                case long longValue:
                    writer.WriteNumberValue(longValue);
                    break;
                case ulong ulongValue:
                    writer.WriteNumberValue(ulongValue);
                    break;
                case float floatValue:
                    writer.WriteNumberValue(floatValue);
                    break;
                case double doubleValue:
                    writer.WriteNumberValue(doubleValue);
                    break;
                case decimal decimalValue:
                    writer.WriteNumberValue(decimalValue);
                    break;
                default:
                    JsonSerializer.Serialize(writer, value, value.GetType());
                    break;
            }
        }

        // SAVE UPLOADED FILE
        private async Task<(string path, string hash)> SaveFileAsync(
            IFormFile file,
            int tenantId,
            CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                throw new InvalidOperationException("Please select a file.");

            if (file.Length > MaxFileSize)
                throw new InvalidOperationException(
                    "File size cannot exceed 10 MB.");

            var extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
                throw new InvalidOperationException(
                    "Only PDF, XLS, XLSX and CSV files are allowed.");

            var folder = Path.Combine(
                _environment.ContentRootPath,
                "PrivateDocuments",
                tenantId.ToString(),
                "GSTImports");

            Directory.CreateDirectory(folder);

            var storedFileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(folder, storedFileName);

            try
            {
                string hash;

                using (var sha256 = SHA256.Create())
                await using (var input = file.OpenReadStream())
                {
                    var hashBytes = await sha256.ComputeHashAsync(
                        input,
                        cancellationToken);

                    hash = Convert.ToHexString(hashBytes);
                    input.Position = 0;

                    await using var output = new FileStream(
                        fullPath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None);

                    await input.CopyToAsync(
                        output,
                        cancellationToken);
                }

                var relativePath = Path.Combine(
                    "PrivateDocuments",
                    tenantId.ToString(),
                    "GSTImports",
                    storedFileName);

                return (relativePath, hash);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "GST Import file saving failed. FileName: {FileName}, TenantId: {TenantId}, Path: {Path}",
                    file.FileName,
                    tenantId,
                    fullPath
                );

                TryDeleteFile(fullPath, "failed file upload");

                throw;
            }
        }

        // VALIDATION
        private static void ValidateImport(
            string importType,
            string fileName,
            int totalRecords,
            int successRecords,
            int failedRecords)
        {
            if (string.IsNullOrWhiteSpace(importType))
                throw new InvalidOperationException(
                    "Import type is required.");

            if (string.IsNullOrWhiteSpace(fileName))
                throw new InvalidOperationException(
                    "File name is required.");

            var extension = Path.GetExtension(fileName);

            if (!AllowedExtensions.Contains(
                extension,
                StringComparer.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Only PDF, Excel and CSV files are allowed.");
            }

            if (totalRecords < 0 ||
                successRecords < 0 ||
                failedRecords < 0)
            {
                throw new InvalidOperationException(
                    "Record counts cannot be negative.");
            }

            if (totalRecords != successRecords + failedRecords)
            {
                throw new InvalidOperationException(
                    "Total records must equal success records plus failed records.");
            }
        }

        // SAFE PHYSICAL PATH
        private string GetSafeFullPath(string relativePath)
        {
            var privateRoot = Path.GetFullPath(
                Path.Combine(
                    _environment.ContentRootPath,
                    "PrivateDocuments"));

            var fullPath = Path.GetFullPath(
                Path.Combine(
                    _environment.ContentRootPath,
                    relativePath));

            var prefix = privateRoot + Path.DirectorySeparatorChar;

            if (!fullPath.StartsWith(
                prefix,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException(
                    "Invalid GST Import file path.");
            }

            return fullPath;
        }

        // GET GST IMPORTS
        private IQueryable<GSTImport> GetGSTImports()
        {
            return _context.Set<GSTImport>()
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

        // FILE CLEANUP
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
                    "Unable to remove file after {Operation}.",
                    operation);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Unable to remove file after {Operation}.",
                    operation);
            }
        }

        // RESPONSE MAPPING
        private static GSTImportResponseDto MapToResponse(
            GSTImport entity)
        {
            return new GSTImportResponseDto
            {
                GSTImportId = entity.GSTImportId,

                TenantId = entity.TenantId,
                ClientId = entity.ClientId,
                GSTRegistrationId = entity.GSTRegistrationId,

                ImportType = entity.ImportType,
                ReturnPeriod = entity.ReturnPeriod,

                FileName = entity.FileName,
                FilePath = entity.FilePath,
                FileHash = entity.FileHash,

                ImportedAt = entity.ImportedAt,
                ImportedBy = entity.ImportedBy,

                TotalRecords = entity.TotalRecords,
                SuccessRecords = entity.SuccessRecords,
                FailedRecords = entity.FailedRecords,

                ImportStatus = entity.ImportStatus,
                ErrorMessage = entity.ErrorMessage,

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
