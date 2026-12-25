
IF OBJECT_ID(N'dbo.GSTReturnValidations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GSTReturnValidations
    (
        GSTReturnValidationId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        GSTReturnId INT NOT NULL,

        ErrorCode VARCHAR(50) NULL,
        ErrorMessage VARCHAR(1000) NOT NULL,
        Severity VARCHAR(20) NOT NULL,
        SourceReference VARCHAR(200) NULL,

        IsResolved BIT NOT NULL DEFAULT 0,
        ResolvedBy VARCHAR(450) NULL,
        ResolvedAt DATETIME NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;

