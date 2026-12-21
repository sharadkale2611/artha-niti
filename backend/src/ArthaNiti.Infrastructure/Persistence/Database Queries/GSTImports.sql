IF OBJECT_ID(N'dbo.GSTImports', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GSTImports
    (
        GSTImportId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        ClientId INT NOT NULL,
        GSTRegistrationId INT NOT NULL,

        ImportType VARCHAR(50) NOT NULL,
        ReturnPeriod VARCHAR(20) NULL,

        FileName VARCHAR(250) NOT NULL,
        FilePath VARCHAR(500) NULL,
        FileHash VARCHAR(250) NULL,

        ImportedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),
        ImportedBy VARCHAR(450) NULL,

        TotalRecords INT NOT NULL DEFAULT 0,
        SuccessRecords INT NOT NULL DEFAULT 0,
        FailedRecords INT NOT NULL DEFAULT 0,

        ImportStatus VARCHAR(30) NOT NULL DEFAULT 'Pending',
        ErrorMessage VARCHAR(2000) NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;