-- ============================================================
-- 12. SubscriptionPlans
--
-- Examples:
-- FREE, BASIC, PROFESSIONAL, ENTERPRISE
-- ============================================================

IF OBJECT_ID('SubscriptionPlans', 'U') IS NULL
BEGIN
    CREATE TABLE SubscriptionPlans
    (
        SubscriptionPlanId INT IDENTITY(1,1) PRIMARY KEY,

        Code VARCHAR(50) NOT NULL,
        Name VARCHAR(150) NOT NULL,
        Description VARCHAR(1000) NULL,

        TrialDays INT NOT NULL DEFAULT 0,
        GracePeriodDays INT NOT NULL DEFAULT 0,

        DisplayOrder INT NOT NULL DEFAULT 0,

        IsFree BIT NOT NULL DEFAULT 0,
        IsPopular BIT NOT NULL DEFAULT 0,
        IsPublic BIT NOT NULL DEFAULT 1,
        IsDefault BIT NOT NULL DEFAULT 0,
        IsSystemPlan BIT NOT NULL DEFAULT 0,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,

        CONSTRAINT UQ_SubscriptionPlans_Code UNIQUE (Code),
        CONSTRAINT CK_SubscriptionPlans_TrialDays CHECK (TrialDays >= 0),
        CONSTRAINT CK_SubscriptionPlans_GracePeriodDays CHECK (GracePeriodDays >= 0)
    );
END;
