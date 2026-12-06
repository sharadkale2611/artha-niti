
IF OBJECT_ID('Branches', 'U') IS NULL
BEGIN
    CREATE TABLE Branches
    (
        BranchId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL DEFAULT 1,

        Code VARCHAR(50) NOT NULL,

        Name VARCHAR(150) NOT NULL,

        CityId INT NOT NULL,

        Address VARCHAR(500) NULL,

        Email VARCHAR(150) NULL,

        PhoneNumber VARCHAR(20) NULL,

        Logo VARCHAR(500) NULL,

      BranchType varchar(100) NOT NULL,

        IsActive BIT NOT NULL DEFAULT 1,

        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,

        UpdatedBy VARCHAR(450) NULL
    );
END;
