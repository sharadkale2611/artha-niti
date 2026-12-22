-- 3. TAX RATES
IF OBJECT_ID('dbo.TaxRates', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaxRates
    (
        TaxRateId INT IDENTITY(1,1) PRIMARY KEY,
        TenantId INT NOT NULL,
        TaxName VARCHAR(100) NOT NULL,
        TaxComponent VARCHAR(30) NOT NULL,
        TaxType VARCHAR(50) NULL,
        Rate DECIMAL(8,2) NOT NULL,
        EffectiveFrom DATE NOT NULL,
        EffectiveTo DATE NULL,
        Description VARCHAR(500) NULL,
        IsSystemDefault BIT NOT NULL DEFAULT 0,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,
        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;