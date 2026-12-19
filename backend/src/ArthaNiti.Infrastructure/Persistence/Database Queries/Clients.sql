
/* =====================================================
   ARTHANITI - CLIENT MANAGEMENT MODULE
   SQL SERVER DATABASE SCRIPT
   No Foreign Key Constraints
   ===================================================== */


/* =====================================================
   1. CLIENTS
   ===================================================== */

IF OBJECT_ID('Clients', 'U') IS NULL
BEGIN
    CREATE TABLE Clients
    (
        Id BIGINT IDENTITY(1,1) PRIMARY KEY,

        TenantId BIGINT NOT NULL,

        FileNo VARCHAR(30) NOT NULL,

        Name VARCHAR(190) NOT NULL,

        ClientType VARCHAR(20) NOT NULL,

        PAN VARCHAR(10) NULL,
        GSTIN VARCHAR(15) NULL,
        TAN VARCHAR(10) NULL,
        CIN VARCHAR(21) NULL,

        Email VARCHAR(190) NULL,
        Phone VARCHAR(20) NULL,

        Address NVARCHAR(MAX) NULL,

        StateId INT NULL,
        CityId INT NULL,
        GroupId BIGINT NULL,
        AssignedTo BIGINT NULL,
		ServiceName VARCHAR(150) NULL,

ReturnFrequency VARCHAR(20) NOT NULL DEFAULT 'Monthly',

        Status VARCHAR(20) NOT NULL DEFAULT 'Active',

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,

        IsDeleted BIT NOT NULL DEFAULT 0,
        DeletedAt DATETIME NULL,
        DeletedBy VARCHAR(450) NULL,

        CONSTRAINT CK_Clients_ClientType
        CHECK (ClientType IN
        ('Company', 'Firm', 'Individual', 'Trust', 'LLP')),

        CONSTRAINT CK_Clients_Status
        CHECK (Status IN ('Active', 'Inactive'))
    );

    CREATE UNIQUE INDEX UX_Clients_Tenant_FileNo
    ON Clients(TenantId, FileNo)
    WHERE IsDeleted = 0;
END;


/* =====================================================
   2. CLIENT GROUPS
   ===================================================== */

IF OBJECT_ID('ClientGroups', 'U') IS NULL
BEGIN
    CREATE TABLE ClientGroups
    (
        Id BIGINT IDENTITY(1,1) PRIMARY KEY,

        TenantId BIGINT NOT NULL,

        Name VARCHAR(120) NOT NULL,

        Description VARCHAR(255) NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL
    );
END;
IF NOT EXISTS (
    SELECT 1
    FROM ClientGroups
    WHERE TenantId = 1
      AND Name = 'Default Group'
      AND IsDeleted = 0
)
BEGIN
    INSERT INTO ClientGroups
    (
        TenantId,
        Name,
        Description,
        IsActive,
        IsDeleted,
        CreatedAt,
        CreatedBy
    )
    VALUES
    (
        1,
        'Default Group',
        'Default client group',
        1,
        0,
        GETDATE(),
        'System'
    );
END;


/* =====================================================
   3. ONBOARDING STAGES
   ===================================================== */

IF OBJECT_ID('OnboardingStages', 'U') IS NULL
BEGIN
    CREATE TABLE OnboardingStages
    (
        Id BIGINT IDENTITY(1,1) PRIMARY KEY,

        Name VARCHAR(100) NOT NULL,

        Code VARCHAR(50) NOT NULL,

        Description VARCHAR(255) NULL,

        SortOrder INT NOT NULL DEFAULT 0,

        ProgressPercent TINYINT NOT NULL DEFAULT 0,

        IsActive BIT NOT NULL DEFAULT 1,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

        CONSTRAINT UQ_OnboardingStages_Code
        UNIQUE (Code),

        CONSTRAINT CK_OnboardingStages_Progress
        CHECK (ProgressPercent BETWEEN 0 AND 100)
    );
END;


/* =====================================================
   4. CLIENT ONBOARDING
   ===================================================== */

IF OBJECT_ID('ClientOnboardings', 'U') IS NULL
BEGIN
    CREATE TABLE ClientOnboardings
    (
        Id BIGINT IDENTITY(1,1) PRIMARY KEY,

        TenantId BIGINT NOT NULL,

        ClientId BIGINT NOT NULL,

        StageId BIGINT NOT NULL,

        ProgressPercent TINYINT NOT NULL DEFAULT 0,

        AssignedTo BIGINT NULL,

        OnboardingStatus VARCHAR(30) NOT NULL DEFAULT 'InProgress',

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,

        UpdatedBy VARCHAR(450) NULL,

        CompletedAt DATETIME NULL,

        SignedOffAt DATETIME NULL,

        SignedOffBy VARCHAR(450) NULL,

        IsDeleted BIT NOT NULL DEFAULT 0,

        CONSTRAINT CK_ClientOnboarding_Progress
        CHECK (ProgressPercent BETWEEN 0 AND 100),

        CONSTRAINT CK_ClientOnboarding_Status
        CHECK (OnboardingStatus IN
        ('InProgress', 'AwaitingSignOff', 'Completed', 'Rejected'))
    );
END;


/* =====================================================
   5. CLIENT CONTACTS
   ===================================================== */

IF OBJECT_ID('ClientContacts', 'U') IS NULL
BEGIN
    CREATE TABLE ClientContacts
    (
        Id BIGINT IDENTITY(1,1) PRIMARY KEY,

        TenantId BIGINT NOT NULL,

        ClientId BIGINT NOT NULL,

        Name VARCHAR(150) NOT NULL,

        Designation VARCHAR(100) NULL,

        Phone VARCHAR(20) NULL,

        Email VARCHAR(190) NULL,

        IsPrimary BIT NOT NULL DEFAULT 0,

        IsActive BIT NOT NULL DEFAULT 1,

        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,

        UpdatedBy VARCHAR(450) NULL
    );
END;


/* =====================================================
   6. CLIENT MAILS
   ===================================================== */

IF OBJECT_ID('ClientMails', 'U') IS NULL
BEGIN
    CREATE TABLE ClientMails
    (
        Id BIGINT IDENTITY(1,1) PRIMARY KEY,

        TenantId BIGINT NOT NULL,

        ClientId BIGINT NOT NULL,

        Subject VARCHAR(255) NOT NULL,

        Body NVARCHAR(MAX) NULL,

        SentTo VARCHAR(190) NULL,

        SentAt DATETIME NULL,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

        CreatedBy VARCHAR(450) NULL
    );
END;


/* =====================================================
   7. CLIENT WORK PLANS
   ===================================================== */

IF OBJECT_ID('ClientWorkPlans', 'U') IS NULL
BEGIN
    CREATE TABLE ClientWorkPlans
    (
        Id BIGINT IDENTITY(1,1) PRIMARY KEY,

        TenantId BIGINT NOT NULL,

        ClientId BIGINT NOT NULL,

        ServiceId BIGINT NULL,

        FinancialYearId BIGINT NULL,

        Frequency VARCHAR(20) NOT NULL,

        StartPeriod VARCHAR(10) NOT NULL,

        AssignedTo BIGINT NULL,

        Status VARCHAR(20) NOT NULL DEFAULT 'Planned',

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,

        UpdatedBy VARCHAR(450) NULL,

        CONSTRAINT CK_ClientWorkPlans_Frequency
        CHECK (Frequency IN ('Monthly', 'Quarterly', 'Yearly')),

        CONSTRAINT CK_ClientWorkPlans_Status
        CHECK (Status IN ('Planned', 'Active', 'Completed'))
    );
END;





DROP INDEX UX_ClientOnboardingSteps_Tenant_Client_Step
ON dbo.ClientOnboardingSteps;