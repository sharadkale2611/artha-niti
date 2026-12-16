IF OBJECT_ID(N'dbo.DocumentChecklists', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentChecklists
    (
        DocumentChecklistId BIGINT IDENTITY(1,1) PRIMARY KEY,
        TenantId INT NOT NULL,
        ClientId BIGINT NULL,
        ServiceId BIGINT NULL,
        Name VARCHAR(150) NOT NULL,
        DueDate DATE NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,
        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;
