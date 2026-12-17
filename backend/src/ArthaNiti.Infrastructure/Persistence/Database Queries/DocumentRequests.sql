-- Status: 1 = Sent, 2 = Partial, 3 = Received

IF OBJECT_ID(N'dbo.DocumentRequests', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentRequests
    (
        DocumentRequestId BIGINT IDENTITY(1,1) PRIMARY KEY,
        TenantId INT NOT NULL,
        ClientId BIGINT NULL,
        ChecklistId BIGINT NOT NULL,
        RequestedOn DATE NOT NULL DEFAULT CONVERT(DATE, GETDATE()),
        Status INT NOT NULL DEFAULT 1,
        ReminderCount INT NOT NULL DEFAULT 0,
        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,
        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;
