IF OBJECT_ID('SubscriptionPlanFeatures', 'U') IS NULL
BEGIN
    CREATE TABLE SubscriptionPlanFeatures
    (
        SubscriptionPlanFeatureId INT IDENTITY(1,1) PRIMARY KEY,

        SubscriptionPlanId INT NOT NULL,
        SubscriptionFeatureId INT NOT NULL,

        IsEnabled BIT NOT NULL DEFAULT 1,
        IsUnlimited BIT NOT NULL DEFAULT 0,

        LimitValue BIGINT NULL,
        FeatureValue VARCHAR(500) NULL,

        ResetPeriod INT NOT NULL DEFAULT 0,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,

        CONSTRAINT UQ_SubscriptionPlanFeatures_Assignment UNIQUE (SubscriptionPlanId, SubscriptionFeatureId),
        CONSTRAINT CK_SubscriptionPlanFeatures_LimitValue CHECK (LimitValue IS NULL OR LimitValue >= 0),
        CONSTRAINT CK_SubscriptionPlanFeatures_ResetPeriod CHECK (ResetPeriod IN (0, 1, 2, 3, 4, 5))
    );
END;
