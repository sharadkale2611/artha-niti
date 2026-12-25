
IF OBJECT_ID('dbo.GSTChallans', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GSTChallans
    (
        GSTChallanId INT IDENTITY(1,1) PRIMARY KEY,
        TenantId INT NOT NULL,
        ClientId INT NOT NULL,
        GSTRegistrationId INT NOT NULL,
        GSTReturnId INT NULL,
        ChallanNumber VARCHAR(100) NULL,
        CPIN VARCHAR(30) NULL,
        CIN VARCHAR(30) NULL,
        ChallanDate DATE NOT NULL,
        ReturnPeriod VARCHAR(20) NULL,
        IGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        CGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        SGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        CESSAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        InterestAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        LateFeeAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        PaymentMode VARCHAR(50) NULL,
        PaymentReference VARCHAR(150) NULL,
        PaymentDate DATETIME NULL,
        PaymentStatus VARCHAR(30) NOT NULL DEFAULT 'Pending',
        ReceiptPath VARCHAR(500) NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CreatedBy VARCHAR(450) NULL,
        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;