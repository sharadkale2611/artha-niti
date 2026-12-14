
IF OBJECT_ID(N'dbo.PlanModuleMappings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PlanModuleMappings
    (
        PlanModuleMappingId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        SubscriptionPlanId INT NOT NULL,
        ModuleId INT NOT NULL,

        IsIncluded BIT NOT NULL DEFAULT 0,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,
        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;
