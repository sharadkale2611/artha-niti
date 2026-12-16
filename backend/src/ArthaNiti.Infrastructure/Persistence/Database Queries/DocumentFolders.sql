IF OBJECT_ID(N'dbo.DocumentFolders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentFolders
    (
        DocumentFolderId BIGINT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        ClientId BIGINT NOT NULL,
        ParentId BIGINT NULL,

        Name VARCHAR(150) NOT NULL,
        IsSystem BIT NOT NULL DEFAULT 0,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;