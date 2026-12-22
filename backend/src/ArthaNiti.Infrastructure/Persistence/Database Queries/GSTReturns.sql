-- ReturnType: GSTR-1 / GSTR-3B
-- ReturnStatus: 1 = Draft, 2 = Pending Review,
--               3 = Approved, 4 = Submitted, 5 = Filed

IF OBJECT_ID(N'dbo.GSTReturns', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GSTReturns
    (
        GSTReturnId BIGINT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        ClientId BIGINT NOT NULL,
        GSTRegistrationId BIGINT NOT NULL,
        FinancialYearId BIGINT NULL,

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

        ReturnStatus INT NOT NULL DEFAULT 1,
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