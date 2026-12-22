IF OBJECT_ID(N'dbo.FinancialYears', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.FinancialYears
    (
        FinancialYearId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,

        YearName VARCHAR(20) NOT NULL,
        StartDate DATE NOT NULL,
        EndDate DATE NOT NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,

    );
END;
