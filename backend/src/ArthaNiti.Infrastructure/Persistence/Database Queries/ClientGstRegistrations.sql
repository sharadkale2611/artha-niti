IF OBJECT_ID('dbo.ClientGSTRegistrations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ClientGSTRegistrations
    (
        GSTRegistrationId INT IDENTITY(1,1) PRIMARY KEY,
        AuthorizedSignatoryName VARCHAR(200) NULL,
        AuthorizedSignatoryPAN VARCHAR(10) NULL,
        TenantId INT NOT NULL,
        ClientId INT NOT NULL,
        GSTIN VARCHAR(15) NOT NULL,
        LegalName VARCHAR(200) NOT NULL,
        TradeName VARCHAR(200) NULL,
        RegistrationType VARCHAR(50) NOT NULL,
        RegistrationDate DATE NULL,
        StateId INT NOT NULL,
        IsComposition BIT NOT NULL DEFAULT 0,
        IsReverseChargeApplicable BIT NOT NULL DEFAULT 0,
        FilingFrequency VARCHAR(30) NULL,
        IsPrimary BIT NOT NULL DEFAULT 0,
        Status VARCHAR(30) NOT NULL DEFAULT 'Active',

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CreatedBy VARCHAR(450) NULL,
        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,

        UNIQUE (TenantId, GSTIN)
    );
END;