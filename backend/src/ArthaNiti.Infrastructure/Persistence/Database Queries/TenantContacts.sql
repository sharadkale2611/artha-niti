IF OBJECT_ID(N'dbo.TenantContacts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TenantContacts
    (
        TenantContactId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,

        ContactPersonName VARCHAR(150) NOT NULL,
        Email VARCHAR(256) NOT NULL,
        PhoneNumber VARCHAR(30) NOT NULL,

        GSTIN VARCHAR(15) NULL,
        PAN VARCHAR(10) NULL,

		City VARCHAR(150) NOT NULL,
        State VARCHAR(100) NULL,
        PinCode VARCHAR(6) NULL,
        Address VARCHAR(500) NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;