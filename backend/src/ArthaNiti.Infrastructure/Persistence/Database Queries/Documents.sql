IF OBJECT_ID(N'dbo.Documents', N'U') IS NULL  
BEGIN
    CREATE TABLE dbo.Documents
    (
        DocumentId BIGINT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        DocumentFolderId BIGINT NOT NULL,
        ClientId BIGINT NOT NULL,
        DocumentTypeId INT NOT NULL,

        FileName VARCHAR(255) NOT NULL,
        FilePath VARCHAR(500) NOT NULL,
        MimeType VARCHAR(80) NOT NULL,
        SizeKb INT NOT NULL,

        FinancialYearId INT NOT NULL,
        Status INT NOT NULL DEFAULT 2,
        UploadedBy VARCHAR(450) NOT NULL,
        DeletedAt DATETIME NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,

    );
END;