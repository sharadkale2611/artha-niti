IF OBJECT_ID(N'dbo.DocumentChecklistItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentChecklistItems
    (
        DocumentChecklistItemId BIGINT IDENTITY(1,1) PRIMARY KEY,
        TenantId INT NOT NULL,
        ChecklistId BIGINT NOT NULL,
        Title VARCHAR(200) NOT NULL,
        IsReceived BIT NOT NULL DEFAULT 0,
        DocumentId BIGINT NULL,
        ReceivedOn DATE NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,
        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;
