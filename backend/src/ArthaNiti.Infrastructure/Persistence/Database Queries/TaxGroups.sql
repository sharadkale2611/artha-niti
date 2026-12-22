IF OBJECT_ID(N'dbo.TaxGroups', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaxGroups
    (
        TaxGroupId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        GroupName VARCHAR(150) NOT NULL,
        Description VARCHAR(500) NULL,
        EffectiveFrom DATE NULL,
        EffectiveTo DATE NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;