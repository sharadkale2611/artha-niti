IF OBJECT_ID(N'dbo.TenantSubscriptionHistories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TenantSubscriptionHistories
    (
        TenantSubscriptionHistoryId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        TenantSubscriptionId INT NOT NULL,

        PreviousSubscriptionPlanId INT NULL,
        NewSubscriptionPlanId INT NULL,

        PreviousSubscriptionPlanPriceId INT NULL,
        NewSubscriptionPlanPriceId INT NULL,

        PreviousStatus INT NULL,
        NewStatus INT NULL,

        PreviousBillingCycle INT NULL,
        NewBillingCycle INT NULL,

        PreviousAmount DECIMAL(18,2) NULL,
        NewAmount DECIMAL(18,2) NULL,

        PreviousEndDate DATETIME NULL,
        NewEndDate DATETIME NULL,

        CurrencyCode VARCHAR(3) NULL,

        ActionType INT NOT NULL,

        Reason VARCHAR(500) NULL,
        Remarks VARCHAR(1000) NULL,

        EffectiveDate DATETIME NOT NULL DEFAULT GETDATE(),

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,
    );
END;