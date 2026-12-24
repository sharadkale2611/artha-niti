
IF OBJECT_ID(N'dbo.GSTReturns', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GSTReturns
    (
        GSTReturnId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        ClientId INT NOT NULL,
        GSTRegistrationId INT NOT NULL,
        FinancialYearId INT NULL,

        ReturnType VARCHAR(20) NOT NULL,
        ReturnPeriod VARCHAR(20) NOT NULL,
        DueDate DATE NULL,

        TotalInvoices INT NOT NULL DEFAULT 0,
        TaxableValue DECIMAL(18,2) NOT NULL DEFAULT 0,

        IGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        CGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        SGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        CESSAmount DECIMAL(18,2) NOT NULL DEFAULT 0,

        NetTaxLiability DECIMAL(18,2) NOT NULL DEFAULT 0,

        ReturnStatus VARCHAR(30) NOT NULL DEFAULT 'Draft',
        VersionNumber INT NOT NULL DEFAULT 1,

        PreparedBy VARCHAR(450) NULL,
        PreparedAt DATETIME NULL,

        SubmittedForReviewAt DATETIME NULL,

        ApprovedBy VARCHAR(450) NULL,
        ApprovedAt DATETIME NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;
