IF OBJECT_ID('dbo.GSTImportLines', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GSTImportLines
    (
        GSTImportLineId INT IDENTITY(1,1) PRIMARY KEY,
        TenantId INT NOT NULL,
        GSTImportId INT NOT NULL,
        SupplierGSTIN VARCHAR(15) NULL,
        SupplierName VARCHAR(200) NULL,
        DocumentNumber VARCHAR(100) NULL,
        DocumentDate DATE NULL,
        DocumentType VARCHAR(30) NULL,
        TaxableValue DECIMAL(18,2) NOT NULL DEFAULT 0,
        IGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        CGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        SGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        CESSAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        RawData VARCHAR(MAX) NULL,
        ValidationStatus VARCHAR(30) NULL,
        ErrorMessage VARCHAR(2000) NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,
        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;