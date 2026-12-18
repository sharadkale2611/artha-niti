/*
  ArthaNiti Client module database alignment.
  Execute against the application database after Clients.sql.
*/

IF OBJECT_ID('dbo.Clients', 'U') IS NOT NULL
BEGIN
    IF COL_LENGTH('dbo.Clients', 'AssignedTo') IS NULL
    BEGIN
        ALTER TABLE dbo.Clients ADD AssignedTo BIGINT NULL;
    END
    ELSE IF EXISTS (
        SELECT 1
        FROM sys.columns
        WHERE object_id = OBJECT_ID('dbo.Clients')
          AND name = 'AssignedTo'
          AND system_type_id <> 127
    )
    BEGIN
        ALTER TABLE dbo.Clients
        ALTER COLUMN AssignedTo BIGINT NULL;
    END
END

IF OBJECT_ID('dbo.ClientOnboardings', 'U') IS NOT NULL
BEGIN
    IF COL_LENGTH('dbo.ClientOnboardings', 'AssignedTo') IS NULL
    BEGIN
        ALTER TABLE dbo.ClientOnboardings ADD AssignedTo BIGINT NULL;
    END
    ELSE IF EXISTS (
        SELECT 1
        FROM sys.columns
        WHERE object_id = OBJECT_ID('dbo.ClientOnboardings')
          AND name = 'AssignedTo'
          AND system_type_id <> 127
    )
    BEGIN
        ALTER TABLE dbo.ClientOnboardings
        ALTER COLUMN AssignedTo BIGINT NULL;
    END
END

IF COL_LENGTH('dbo.Clients', 'IsDeleted') IS NULL
BEGIN
    ALTER TABLE dbo.Clients ADD IsDeleted BIT NOT NULL DEFAULT 0;
END

IF COL_LENGTH('dbo.Clients', 'DeletedAt') IS NULL
BEGIN
    ALTER TABLE dbo.Clients ADD DeletedAt DATETIME NULL;
END

IF COL_LENGTH('dbo.Clients', 'DeletedBy') IS NULL
BEGIN
    ALTER TABLE dbo.Clients ADD DeletedBy VARCHAR(450) NULL;
END

IF COL_LENGTH('dbo.ClientOnboardings', 'IsDeleted') IS NULL
BEGIN
    ALTER TABLE dbo.ClientOnboardings ADD IsDeleted BIT NOT NULL DEFAULT 0;
END

IF OBJECT_ID('dbo.Clients', 'U') IS NOT NULL
BEGIN
    IF EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID('dbo.Clients')
          AND name = 'UX_Clients_Tenant_FileNo'
          AND has_filter = 0
    )
    BEGIN
        DROP INDEX UX_Clients_Tenant_FileNo ON dbo.Clients;
    END

    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID('dbo.Clients')
          AND name = 'UX_Clients_Tenant_FileNo'
    )
    BEGIN
        CREATE UNIQUE INDEX UX_Clients_Tenant_FileNo
            ON dbo.Clients(TenantId, FileNo)
            WHERE IsDeleted = 0;
    END
END

IF OBJECT_ID('dbo.OnboardingStages', 'U') IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.OnboardingStages WHERE Code = 'BASIC_INFO')
        INSERT INTO dbo.OnboardingStages (Name, Code, Description, SortOrder, ProgressPercent, IsActive)
        VALUES ('Basic Information', 'BASIC_INFO', 'Client details captured', 10, 33, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.OnboardingStages WHERE Code = 'VERIFICATION')
        INSERT INTO dbo.OnboardingStages (Name, Code, Description, SortOrder, ProgressPercent, IsActive)
        VALUES ('Verification', 'VERIFICATION', 'Client details verified', 20, 67, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.OnboardingStages WHERE Code = 'APPROVAL')
        INSERT INTO dbo.OnboardingStages (Name, Code, Description, SortOrder, ProgressPercent, IsActive)
        VALUES ('Approval', 'APPROVAL', 'Client onboarding approved', 30, 100, 1);

    UPDATE dbo.OnboardingStages SET ProgressPercent = 33 WHERE Code = 'BASIC_INFO';
    UPDATE dbo.OnboardingStages SET ProgressPercent = 67 WHERE Code = 'VERIFICATION';
    UPDATE dbo.OnboardingStages SET ProgressPercent = 100 WHERE Code = 'APPROVAL';
END
