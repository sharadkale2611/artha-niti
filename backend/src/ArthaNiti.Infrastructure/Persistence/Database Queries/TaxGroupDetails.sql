-- 5. TAX GROUP DETAILS
IF OBJECT_ID('dbo.TaxGroupDetails', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaxGroupDetails
    (
        TaxGroupDetailId INT IDENTITY(1,1) PRIMARY KEY,
        TenantId INT NOT NULL,
        TaxGroupId INT NOT NULL,
        TaxRateId INT NOT NULL,
        Sequence INT NOT NULL DEFAULT 1,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CreatedBy VARCHAR(450) NULL,
        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;