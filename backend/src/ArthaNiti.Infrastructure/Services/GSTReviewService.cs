using ArthaNiti.Application.DTOs.GSTReviews;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ArthaNiti.Infrastructure.Services;

public class GSTReviewService : IGSTReviewService
{
    private readonly ArthaNitiDbContext _context;

    public GSTReviewService(ArthaNitiDbContext context)
    {
        _context = context;
    }

    public async Task<List<GSTReviewResponseDto>> GetAllAsync(int tenantId)
    {
        var reviews = await _context.GSTReviews.AsNoTracking()
            .Where(x => x.TenantId == tenantId && !x.IsDeleted)
            .OrderByDescending(x => x.AssignedAt)
            .ThenByDescending(x => x.GSTReviewId)
            .ToListAsync();

        var clientIds = reviews.Select(x => (long)x.ClientId).Distinct().ToList();
        var reviewerIds = reviews.Where(x => x.ReviewerId.HasValue)
            .Select(x => x.ReviewerId!.Value).Distinct().ToList();
        var returnIds = reviews.Select(x => x.GSTReturnId).Distinct().ToList();

        var clients = await _context.Clients.AsNoTracking()
            .Where(x => clientIds.Contains(x.Id) && x.TenantId == tenantId)
            .ToDictionaryAsync(x => x.Id, x => x.Name);
        var reviewers = await _context.Staff.AsNoTracking()
            .Where(x => x.TenantId == tenantId && reviewerIds.Contains(x.StaffId))
            .ToDictionaryAsync(x => x.StaffId, x => (x.FirstName + " " + x.LastName).Trim());
        var returns = await _context.GSTTransactions.AsNoTracking()
            .Where(x => x.TenantId == tenantId && returnIds.Contains(x.GSTTransactionId) && !x.IsDeleted)
            .ToDictionaryAsync(x => x.GSTTransactionId, x => x);

        return reviews.Select(x => Map(x,
            clients.GetValueOrDefault(x.ClientId),
            x.ReviewerId.HasValue ? reviewers.GetValueOrDefault(x.ReviewerId.Value) : null,
            returns.GetValueOrDefault(x.GSTReturnId))).ToList();
    }

    public async Task<GSTReviewResponseDto?> GetByIdAsync(int tenantId, int id)
    {
        var review = await _context.GSTReviews.AsNoTracking()
            .FirstOrDefaultAsync(x => x.GSTReviewId == id && x.TenantId == tenantId && !x.IsDeleted);
        if (review == null) return null;

        var client = await _context.Clients.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == (long)review.ClientId && x.TenantId == tenantId);
        var reviewer = review.ReviewerId.HasValue
            ? await _context.Staff.AsNoTracking()
                .FirstOrDefaultAsync(x => x.StaffId == review.ReviewerId.Value && x.TenantId == tenantId)
            : null;
        var gstReturn = await _context.GSTTransactions.AsNoTracking()
            .FirstOrDefaultAsync(x => x.GSTTransactionId == review.GSTReturnId &&
                                      x.TenantId == tenantId && !x.IsDeleted);

        return Map(review,
            client?.Name,
            reviewer == null ? null : (reviewer.FirstName + " " + reviewer.LastName).Trim(),
            gstReturn);
    }

    public async Task<GSTReviewResponseDto> CreateAsync(int tenantId, string userId, GSTReviewRequestDto dto)
    {
        Validate(dto);
        await ValidateReferences(tenantId, dto);

        var now = DateTime.UtcNow;
        var entity = new GSTReview
        {
            TenantId = tenantId,
            ClientId = dto.ClientId,
            GSTReturnId = dto.GSTReturnId,
            ReviewLevel = dto.ReviewLevel.Trim(),
            ReviewerId = dto.ReviewerId,
            Decision = dto.Decision,
            Comments = dto.Comments?.Trim(),
            AssignedAt = dto.AssignedAt ?? now,
            DueDate = dto.DueDate,
            ReviewedAt = GetReviewedAt(dto.Decision, dto.ReviewedAt, now),
            IsActive = dto.IsActive,
            IsDeleted = false,
            CreatedAt = now,
            CreatedBy = userId
        };

        _context.GSTReviews.Add(entity);
        await _context.SaveChangesAsync();
        return (await GetByIdAsync(tenantId, entity.GSTReviewId))!;
    }

    public async Task<GSTReviewResponseDto?> UpdateAsync(int tenantId, int id, string userId, GSTReviewRequestDto dto)
    {
        Validate(dto);
        var entity = await _context.GSTReviews
            .FirstOrDefaultAsync(x => x.GSTReviewId == id && x.TenantId == tenantId && !x.IsDeleted);
        if (entity == null) return null;

        await ValidateReferences(tenantId, dto);
        entity.ClientId = dto.ClientId;
        entity.GSTReturnId = dto.GSTReturnId;
        entity.ReviewLevel = dto.ReviewLevel.Trim();
        entity.ReviewerId = dto.ReviewerId;
        entity.Decision = dto.Decision;
        entity.Comments = dto.Comments?.Trim();
        entity.AssignedAt = dto.AssignedAt ?? entity.AssignedAt;
        entity.DueDate = dto.DueDate;
        entity.ReviewedAt = GetReviewedAt(dto.Decision, dto.ReviewedAt, DateTime.UtcNow);
        entity.IsActive = dto.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = userId;

        await _context.SaveChangesAsync();
        return await GetByIdAsync(tenantId, id);
    }

    public async Task<bool> DeleteAsync(int tenantId, int id, string userId)
    {
        var entity = await _context.GSTReviews
            .FirstOrDefaultAsync(x => x.GSTReviewId == id && x.TenantId == tenantId && !x.IsDeleted);
        if (entity == null) return false;

        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = userId;
        await _context.SaveChangesAsync();
        return true;
    }

    private static void Validate(GSTReviewRequestDto dto)
    {
        if (dto.ClientId <= 0) throw new ArgumentException("Client is required.");
        if (dto.GSTReturnId <= 0) throw new ArgumentException("GST return is required.");
        if (!new[] { "Self", "FirstLevel", "SecondLevel", "Final" }.Contains(dto.ReviewLevel))
            throw new ArgumentException("Invalid review level.");
        if (!new[] { "Pending", "Approved", "Rejected", "ChangesRequested" }.Contains(dto.Decision))
            throw new ArgumentException("Invalid decision.");
        if (dto.DueDate.HasValue && dto.AssignedAt.HasValue && dto.DueDate.Value.Date < dto.AssignedAt.Value.Date)
            throw new ArgumentException("Due date cannot be earlier than assigned date.");
    }

    private async Task ValidateReferences(int tenantId, GSTReviewRequestDto dto)
    {
        if (!await _context.Clients.AnyAsync(x => x.Id == (long)dto.ClientId && x.TenantId == tenantId))
            throw new InvalidOperationException("Client not found.");
        if (!await _context.GSTTransactions.AnyAsync(x =>
                x.GSTTransactionId == dto.GSTReturnId && x.TenantId == tenantId && !x.IsDeleted))
            throw new InvalidOperationException("GST return not found.");
        if (dto.ReviewerId.HasValue &&
            !await _context.Staff.AnyAsync(x =>
                x.StaffId == dto.ReviewerId.Value && x.TenantId == tenantId && !x.IsDeleted))
            throw new InvalidOperationException("Reviewer not found.");
    }

    private static DateTime? GetReviewedAt(string decision, DateTime? supplied, DateTime now)
    {
        if (decision == "Approved" || decision == "Rejected")
            return supplied ?? now;
        return null;
    }

    private static GSTReviewResponseDto Map(GSTReview x, string? clientName,
        string? reviewerName, GSTTransaction? gstReturn)
    {
        return new GSTReviewResponseDto
        {
            GSTReviewId = x.GSTReviewId,
            TenantId = x.TenantId,
            ClientId = x.ClientId,
            ClientName = clientName,
            GSTReturnId = x.GSTReturnId,
            GSTReturn = gstReturn?.TransactionNumber,
            ReturnPeriod = gstReturn?.TransactionDate.ToString("yyyy-MM"),
            ReviewLevel = x.ReviewLevel,
            ReviewerId = x.ReviewerId,
            ReviewerName = reviewerName,
            Decision = x.Decision,
            Comments = x.Comments,
            AssignedAt = x.AssignedAt,
            DueDate = x.DueDate,
            ReviewedAt = x.ReviewedAt,
            IsActive = x.IsActive,
            IsDeleted = x.IsDeleted,
            CreatedAt = x.CreatedAt,
            CreatedBy = x.CreatedBy,
            UpdatedAt = x.UpdatedAt,
            UpdatedBy = x.UpdatedBy
        };
    }
}
