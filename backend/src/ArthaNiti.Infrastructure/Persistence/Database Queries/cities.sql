IF OBJECT_ID('dbo.Cities', 'U') IS NULL
BEGIN

    CREATE TABLE dbo.Cities
    (
        CityId INT IDENTITY(1,1) PRIMARY KEY,

        StateId INT NOT NULL,

        CityName VARCHAR(150) NOT NULL,

        IsActive BIT NOT NULL DEFAULT 1,

        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),

        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,

        UpdatedBy VARCHAR(450) NULL,

        UNIQUE (StateId, CityName)
    );

END;