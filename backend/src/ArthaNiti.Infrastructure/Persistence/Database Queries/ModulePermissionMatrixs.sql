IF OBJECT_ID(N'dbo.ModulePermissionMatrixs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ModulePermissionMatrixs
    (
        MatrixId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        RoleId INT NOT NULL,
        ModuleId INT NOT NULL,

        CanView BIT NOT NULL DEFAULT 0,
        CanCreate BIT NOT NULL DEFAULT 0,
        CanEdit BIT NOT NULL DEFAULT 0,
        CanDelete BIT NOT NULL DEFAULT 0,
        CanApprove BIT NOT NULL DEFAULT 0,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,
        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;