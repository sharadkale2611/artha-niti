IF OBJECT_ID(N'dbo.DocumentTypes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentTypes
    (
        DocumentTypeId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NULL,

        TypeName VARCHAR(150) NOT NULL,
        TypeCode VARCHAR(50) NOT NULL,
        Description VARCHAR(500) NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,

    );
END;
