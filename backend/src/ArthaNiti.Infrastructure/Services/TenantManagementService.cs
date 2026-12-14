
using System.Data;
using System.Text.Json;
using ArthaNiti.Application.DTOs.Tenants;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ArthaNiti.Infrastructure.Services;

public class TenantManagementService : ITenantManagementService
{
    private readonly ArthaNitiDbContext _context;

    public TenantManagementService(ArthaNitiDbContext context)
    {
        _context = context;
    }

    private const string Query = """
    SELECT
        t.TenantId,
        t.TenantCode,
        t.TenantName,
        t.Logo,
        t.Slug,
        t.Email,
        t.PhoneNumber,
        t.Status AS TenantStatus,
        t.IsActive,
        t.CreatedAt,

        ts.TenantSubscriptionId,
        ts.SubscriptionNumber,
        ts.SubscriptionPlanId,
        ts.Status AS SubscriptionStatus,
        ts.SubscriptionAmount,
        ts.SetupFee AS SubscriptionSetupFee,
        ts.TaxPercentage,
        ts.CurrencyCode AS SubscriptionCurrency,
        ts.StartDate,
        ts.EndDate,
        ts.TrialEndDate,
        ts.NextBillingDate,
        ts.GracePeriodEndDate,
        ts.AutoRenew,
        ts.IsCurrent,

        sp.Name AS PlanName,
        sp.Code AS PlanCode,
        sp.IsFree,
        sp.TrialDays,
        sp.GracePeriodDays,

        spprice.OriginalPrice,
        spprice.SellingPrice,
        spprice.SetupFee AS PlanSetupFee,

        CASE ts.Status
            WHEN 1 THEN 'Trial'
            WHEN 2 THEN 'Active'
            WHEN 3 THEN 'Pending Payment'
            WHEN 4 THEN 'Expired'
            WHEN 5 THEN 'Cancelled'
            WHEN 6 THEN 'Suspended'
            WHEN 7 THEN 'Grace Period'
            ELSE 'Unknown'
        END AS SubscriptionStatusName,

        CASE ts.BillingCycle
            WHEN 1 THEN 'Monthly'
            WHEN 2 THEN 'Quarterly'
            WHEN 3 THEN 'Half Yearly'
            WHEN 4 THEN 'Yearly'
            WHEN 5 THEN 'Lifetime'
            ELSE 'Unknown'
        END AS BillingCycleName,

        ISNULL(branchCount.TotalBranches, 0) AS TotalBranches,
        ISNULL(branchCount.ActiveBranches, 0) AS ActiveBranches,

        ISNULL(userCount.TotalUsers, 0) AS TotalUsers,
        ISNULL(userCount.ActiveUsers, 0) AS ActiveUsers,

        ISNULL(features.FeatureJson, '[]') AS FeatureJson

    FROM Tenants t

    OUTER APPLY
    (
        SELECT TOP 1 *
        FROM TenantSubscriptions ts0
        WHERE ts0.TenantId = t.TenantId
          AND ts0.IsCurrent = 1
          AND ts0.IsDeleted = 0
        ORDER BY ts0.TenantSubscriptionId DESC
    ) ts

    LEFT JOIN SubscriptionPlans sp
        ON sp.SubscriptionPlanId = ts.SubscriptionPlanId

    LEFT JOIN SubscriptionPlanPrices spprice
        ON spprice.SubscriptionPlanPriceId = ts.SubscriptionPlanPriceId

    OUTER APPLY
    (
        SELECT
            COUNT(*) AS TotalBranches,
            SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END) AS ActiveBranches
        FROM Branches
        WHERE TenantId = t.TenantId
          AND IsDeleted = 0
    ) branchCount

    OUTER APPLY
    (
        SELECT
            COUNT(*) AS TotalUsers,
            SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END) AS ActiveUsers
        FROM TenantUsers
        WHERE TenantId = t.TenantId
          AND IsDeleted = 0
    ) userCount

    OUTER APPLY
    (
        SELECT
        (
            SELECT
                sf.Code,
                sf.Name,
                sf.ModuleCode,
                sf.FeatureType,
                sf.Unit,
                pf.IsEnabled,
                pf.IsUnlimited,
                pf.LimitValue,
                pf.FeatureValue,
                pf.ResetPeriod,

                CASE pf.ResetPeriod
                    WHEN 0 THEN 'None'
                    WHEN 1 THEN 'Daily'
                    WHEN 2 THEN 'Monthly'
                    WHEN 3 THEN 'Quarterly'
                    WHEN 4 THEN 'Yearly'
                    WHEN 5 THEN 'Billing Cycle'
                    ELSE 'Unknown'
                END AS ResetPeriodName

            FROM SubscriptionPlanFeatures pf

            INNER JOIN SubscriptionFeatures sf
                ON sf.SubscriptionFeatureId = pf.SubscriptionFeatureId

            WHERE pf.SubscriptionPlanId = ts.SubscriptionPlanId
              AND pf.IsActive = 1
              AND pf.IsDeleted = 0
              AND sf.IsActive = 1
              AND sf.IsDeleted = 0

            ORDER BY sf.DisplayOrder

            FOR JSON PATH
        ) AS FeatureJson
    ) features

    WHERE t.IsDeleted = 0
    """;

    public async Task<List<TenantManagementDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var connection = _context.Database.GetDbConnection();

        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync(cancellationToken);

        try
        {
            using var command = connection.CreateCommand();
            command.CommandText = Query;

            using var reader = await command.ExecuteReaderAsync(cancellationToken);

            var result = new List<TenantManagementDto>();

            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(MapTenant(reader));
            }

            return result;
        }
        finally
        {
            if (_context.Database.GetDbConnection().State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }

    public async Task<TenantManagementDto?> GetByIdAsync(
        int tenantId,
        CancellationToken cancellationToken = default)
    {
        var connection = _context.Database.GetDbConnection();

        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync(cancellationToken);

        try
        {
            using var command = connection.CreateCommand();
            command.CommandText = Query + " AND t.TenantId = @TenantId";

            var parameter = command.CreateParameter();
            parameter.ParameterName = "@TenantId";
            parameter.Value = tenantId;
            command.Parameters.Add(parameter);

            using var reader = await command.ExecuteReaderAsync(cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
                return MapTenant(reader);

            return null;
        }
        finally
        {
            if (_context.Database.GetDbConnection().State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }

    private static TenantManagementDto MapTenant(IDataRecord reader)
    {
        var dto = new TenantManagementDto
        {
            TenantId = Get<int>(reader, "TenantId"),
            TenantCode = Get<string>(reader, "TenantCode") ?? "",
            TenantName = Get<string>(reader, "TenantName") ?? "",
            Logo = Get<string?>(reader, "Logo"),
            Slug = Get<string?>(reader, "Slug"),
            Email = Get<string?>(reader, "Email"),
            PhoneNumber = Get<string?>(reader, "PhoneNumber"),
            TenantStatus = Get<int>(reader, "TenantStatus"),
            IsActive = Get<bool>(reader, "IsActive"),
            CreatedAt = Get<DateTime>(reader, "CreatedAt"),

            Usage = new TenantUsageDto
            {
                TotalBranches = Get<int>(reader, "TotalBranches"),
                ActiveBranches = Get<int>(reader, "ActiveBranches"),
                TotalUsers = Get<int>(reader, "TotalUsers"),
                ActiveUsers = Get<int>(reader, "ActiveUsers")
            }
        };

        if (!IsNull(reader, "TenantSubscriptionId"))
        {
            dto.Subscription = new SubscriptionInfoDto
            {
                TenantSubscriptionId =
                    Get<int>(reader, "TenantSubscriptionId"),

                SubscriptionNumber =
                    Get<string>(reader, "SubscriptionNumber") ?? "",

                SubscriptionPlanId =
                    Get<int>(reader, "SubscriptionPlanId"),

                PlanName = Get<string>(reader, "PlanName") ?? "",
                PlanCode = Get<string>(reader, "PlanCode") ?? "",

                Status = Get<int>(reader, "SubscriptionStatus"),
                StatusName = Get<string>(reader, "SubscriptionStatusName") ?? "",

                BillingCycleName = Get<string>(reader, "BillingCycleName") ?? "",
                SubscriptionAmount = Get<decimal>(reader, "SubscriptionAmount"),
                OriginalPrice = Get<decimal>(reader, "OriginalPrice"),
                SellingPrice = Get<decimal>(reader, "SellingPrice"),
                SetupFee = Get<decimal>(reader, "SubscriptionSetupFee"),
                TaxPercentage = Get<decimal>(reader, "TaxPercentage"),
                CurrencyCode = Get<string>(reader, "SubscriptionCurrency") ?? "INR",

                StartDate = Get<DateTime>(reader, "StartDate"),
                EndDate = Get<DateTime?>(reader, "EndDate"),
                TrialEndDate = Get<DateTime?>(reader, "TrialEndDate"),
                NextBillingDate = Get<DateTime?>(reader, "NextBillingDate"),
                GracePeriodEndDate = Get<DateTime?>(reader, "GracePeriodEndDate"),

                AutoRenew = Get<bool>(reader, "AutoRenew"),
                IsCurrent = Get<bool>(reader, "IsCurrent"),
                IsFree = Get<bool>(reader, "IsFree"),

                TrialDays = Get<int>(reader, "TrialDays"),
                GracePeriodDays = Get<int>(reader, "GracePeriodDays")
            };
        }

        var featureJson = Get<string>(reader, "FeatureJson");

        if (!string.IsNullOrWhiteSpace(featureJson))
        {
            dto.PlanFeatures =
                JsonSerializer.Deserialize<List<TenantPlanFeatureDto>>(
                    featureJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<TenantPlanFeatureDto>();
        }

        return dto;
    }

    private static bool IsNull(IDataRecord reader, string column)
        => reader[column] == DBNull.Value;

    private static T Get<T>(IDataRecord reader, string column)
    {
        var value = reader[column];

        if (value == DBNull.Value)
            return default!;

        return (T)Convert.ChangeType(
            value,
            Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T));
    }
}
