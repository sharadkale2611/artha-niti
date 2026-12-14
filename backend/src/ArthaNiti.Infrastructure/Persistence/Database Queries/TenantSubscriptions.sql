-- ============================================================
-- 16. TenantSubscriptions
--
-- Status:
-- 1 = Trial
-- 2 = Active
-- 3 = Pending Payment
-- 4 = Expired
-- 5 = Cancelled
-- 6 = Suspended
-- 7 = Grace Period
--
-- BillingCycle:
-- 1 = Monthly
-- 2 = Quarterly
-- 3 = Half Yearly
-- 4 = Yearly
-- 5 = Lifetime
-- ============================================================

IF OBJECT_ID('TenantSubscriptions', 'U') IS NULL
BEGIN
    CREATE TABLE TenantSubscriptions
    (
        TenantSubscriptionId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,

        SubscriptionPlanId INT NOT NULL,
        SubscriptionPlanPriceId INT NOT NULL,

        SubscriptionNumber VARCHAR(100) NOT NULL,

        BillingCycle INT NOT NULL DEFAULT 1,

        CurrencyCode VARCHAR(3) NOT NULL DEFAULT 'INR',

        SubscriptionAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        SetupFee DECIMAL(18,2) NOT NULL DEFAULT 0,

        TaxPercentage DECIMAL(5,2) NOT NULL DEFAULT 0,
        IsTaxInclusive BIT NOT NULL DEFAULT 0,

        StartDate DATETIME NOT NULL DEFAULT GETDATE(),
        EndDate DATETIME NULL,

        CurrentPeriodStart DATETIME NULL,
        CurrentPeriodEnd DATETIME NULL,

        TrialStartDate DATETIME NULL,
        TrialEndDate DATETIME NULL,

        NextBillingDate DATETIME NULL,
        LastRenewedAt DATETIME NULL,

        GracePeriodEndDate DATETIME NULL,

        CancellationRequestedAt DATETIME NULL,
        CancelledAt DATETIME NULL,
        CancellationReason VARCHAR(500) NULL,

        PaymentProvider VARCHAR(50) NULL,
        ExternalSubscriptionId VARCHAR(250) NULL,
        ExternalCustomerId VARCHAR(250) NULL,

        AutoRenew BIT NOT NULL DEFAULT 0,
        CancelAtPeriodEnd BIT NOT NULL DEFAULT 0,

        IsCurrent BIT NOT NULL DEFAULT 1,

        Status INT NOT NULL DEFAULT 3,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,

        CONSTRAINT UQ_TenantSubscriptions_SubscriptionNumber UNIQUE (SubscriptionNumber),
        CONSTRAINT CK_TenantSubscriptions_Status CHECK (Status IN (1, 2, 3, 4, 5, 6, 7)),
        CONSTRAINT CK_TenantSubscriptions_BillingCycle CHECK (BillingCycle IN (1, 2, 3, 4, 5)),
        CONSTRAINT CK_TenantSubscriptions_Amounts CHECK (SubscriptionAmount >= 0 AND SetupFee >= 0),
        CONSTRAINT CK_TenantSubscriptions_Dates CHECK (EndDate IS NULL OR EndDate >= StartDate)
    );
END;
