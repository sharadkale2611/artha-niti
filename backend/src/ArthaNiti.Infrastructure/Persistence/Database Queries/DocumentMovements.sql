-- Direction: 1 = Inward, 2 = Outward

IF OBJECT_ID(N'dbo.DocumentMovements', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentMovements
    (
        DocumentMovementId BIGINT IDENTITY(1,1) PRIMARY KEY,
        TenantId INT NOT NULL,
        DocumentId BIGINT NULL,
        Direction INT NOT NULL,
        PartyName VARCHAR(150) NOT NULL,
        MovementDate DATE NOT NULL,
        Mode VARCHAR(50) NOT NULL,
        Remarks VARCHAR(255) NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,
        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;
