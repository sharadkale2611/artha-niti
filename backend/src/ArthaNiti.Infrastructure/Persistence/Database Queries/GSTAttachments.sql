
IF OBJECT_ID(N'dbo.GSTAttachments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GSTAttachments
    (
        GSTAttachmentId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        ClientId INT NOT NULL,

        ReferenceType VARCHAR(50) NOT NULL,
        ReferenceId INT NOT NULL,

        DocumentType VARCHAR(100) NULL,

        FileName VARCHAR(250) NOT NULL,
        FilePath VARCHAR(500) NOT NULL,

        FileSize BIGINT NULL,
        ContentType VARCHAR(100) NULL,

        UploadedBy VARCHAR(450) NULL,
        UploadedAt DATETIME NOT NULL DEFAULT GETDATE(),

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,
        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;