IF OBJECT_ID('dbo.States', 'U') IS NULL
BEGIN

    CREATE TABLE dbo.States
    (
        StateId INT IDENTITY(1,1) PRIMARY KEY,

        StateName VARCHAR(150) NOT NULL UNIQUE,

        Code VARCHAR(50) NOT NULL UNIQUE,

        IsActive BIT NOT NULL DEFAULT 1,

        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),

        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,

        UpdatedBy VARCHAR(450) NULL
    );

END;