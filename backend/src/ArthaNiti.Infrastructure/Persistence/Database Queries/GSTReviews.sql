IF OBJECT_ID('dbo.GSTReviews', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GSTReviews
    (
        GSTReviewId INT IDENTITY(1,1) PRIMARY KEY,
        TenantId INT NOT NULL,
        ClientId INT NOT NULL,
        GSTReturnId INT NOT NULL,
        ReviewLevel VARCHAR(30) NOT NULL DEFAULT 'Self',
        ReviewerId INT NULL,
        Decision VARCHAR(30) NOT NULL DEFAULT 'Pending',
        Comments NVARCHAR(1000) NULL,
        AssignedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),
        DueDate DATETIME NULL,
        ReviewedAt DATETIME NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CreatedBy VARCHAR(450) NULL,
        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;
