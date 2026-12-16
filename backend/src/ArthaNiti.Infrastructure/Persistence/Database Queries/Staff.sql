IF OBJECT_ID('dbo.Staff', 'U') IS NULL
BEGIN

    CREATE TABLE dbo.Staff
    (
        StaffId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
         UserId NVARCHAR(450) NULL,


        EmployeeCode VARCHAR(50) NOT NULL,

        FirstName VARCHAR(100) NOT NULL,

        LastName VARCHAR(100) NOT NULL,

        Email VARCHAR(150) NOT NULL,

        Mobile VARCHAR(20) NOT NULL,

        Gender VARCHAR(20) NULL,

        DateOfBirth DATE NULL,

        DateOfJoining DATE NOT NULL,

        EmploymentType VARCHAR(50) NULL,

        Address VARCHAR(500) NULL,

        ProfilePhoto NVARCHAR(max) NULL,

        IsActive BIT NOT NULL DEFAULT 1,

        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,

        UpdatedBy VARCHAR(450) NULL
    );

END;