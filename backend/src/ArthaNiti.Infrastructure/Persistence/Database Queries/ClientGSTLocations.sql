IF OBJECT_ID(N'dbo.ClientGSTLocations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ClientGSTLocations
    (
        GSTLocationId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        ClientId INT NOT NULL,
        GSTRegistrationId INT NOT NULL,

        LocationName VARCHAR(150) NOT NULL,
        LocationCode VARCHAR(50) NULL,

        AddressLine1 VARCHAR(250) NOT NULL,
        AddressLine2 VARCHAR(250) NULL,

        CityId INT NOT NULL,
        StateId INT NOT NULL,
        Pincode VARCHAR(10) NOT NULL,

        IsPrimary BIT NOT NULL DEFAULT 0,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,
        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;