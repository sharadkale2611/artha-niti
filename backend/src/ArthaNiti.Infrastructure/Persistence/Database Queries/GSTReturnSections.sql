IF OBJECT_ID('dbo.GSTReturnSections', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GSTReturnSections
    (
        GSTReturnSectionId INT IDENTITY(1,1) PRIMARY KEY,
        TenantId INT NOT NULL,
        GSTReturnId INT NOT NULL,
        SectionCode VARCHAR(30) NOT NULL,
        SectionName VARCHAR(150) NULL,
        SupplyType VARCHAR(50) NULL,
        TotalRecords INT NOT NULL DEFAULT 0,
        TaxableValue DECIMAL(18,2) NOT NULL DEFAULT 0,
        IGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        CGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        SGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        CESSAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        OtherDetails VARCHAR(MAX) NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,
        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;