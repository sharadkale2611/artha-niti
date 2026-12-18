IF OBJECT_ID('dbo.ClientOnboardingSteps', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ClientOnboardingSteps
    (
        Id BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TenantId BIGINT NOT NULL,
        ClientId BIGINT NOT NULL,
        StepCode VARCHAR(40) NOT NULL,
        StepName VARCHAR(100) NOT NULL,
        SortOrder INT NOT NULL,
        Status VARCHAR(20) NOT NULL,
        Notes NVARCHAR(1000) NULL,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_ClientOnboardingSteps_CreatedAt DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,
        StartedAt DATETIME NULL,
        StartedBy VARCHAR(450) NULL,
        CompletedAt DATETIME NULL,
        CompletedBy VARCHAR(450) NULL,
        RejectedAt DATETIME NULL,
        RejectedBy VARCHAR(450) NULL,
        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,
        CONSTRAINT CK_ClientOnboardingSteps_Status
            CHECK (Status IN ('NotStarted', 'InProgress', 'Completed', 'Rejected'))
    );
END

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.ClientOnboardingSteps')
      AND name = 'UX_ClientOnboardingSteps_Tenant_Client_Step'
)
BEGIN
    CREATE UNIQUE INDEX UX_ClientOnboardingSteps_Tenant_Client_Step
        ON dbo.ClientOnboardingSteps(TenantId, ClientId, StepCode);
END

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.ClientOnboardingSteps')
      AND name = 'IX_ClientOnboardingSteps_Tenant_Client_Order'
)
BEGIN
    CREATE INDEX IX_ClientOnboardingSteps_Tenant_Client_Order
        ON dbo.ClientOnboardingSteps(TenantId, ClientId, SortOrder);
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
END

INSERT INTO dbo.ClientOnboardingSteps
    (TenantId, ClientId, StepCode, StepName, SortOrder, Status, CreatedAt, CreatedBy)
SELECT onboarding.TenantId, onboarding.ClientId, seed.StepCode, seed.StepName,
       seed.SortOrder, seed.Status, GETDATE(), onboarding.CreatedBy
FROM dbo.ClientOnboardings onboarding
LEFT JOIN dbo.OnboardingStages currentStage
    ON currentStage.Id = onboarding.StageId
CROSS APPLY
(
    VALUES
        ('BASIC_INFO', 'Basic Information', 10, 'Completed'),
        ('VERIFICATION', 'Verification', 20,
            CASE WHEN onboarding.OnboardingStatus IN ('AwaitingSignOff', 'Completed')
                 THEN 'Completed'
                 WHEN onboarding.OnboardingStatus = 'Rejected'
                      AND currentStage.Code = 'APPROVAL'
                 THEN 'Completed'
                 WHEN onboarding.OnboardingStatus = 'Rejected'
                 THEN 'Rejected'
                 ELSE 'InProgress' END),
        ('APPROVAL', 'Approval', 30,
            CASE WHEN onboarding.OnboardingStatus IN ('AwaitingSignOff', 'Completed')
                 THEN 'Completed'
                 WHEN onboarding.OnboardingStatus = 'Rejected'
                      AND currentStage.Code = 'APPROVAL'
                 THEN 'Rejected'
                 ELSE 'NotStarted' END)
) seed(StepCode, StepName, SortOrder, Status)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.ClientOnboardingSteps existing
    WHERE existing.TenantId = onboarding.TenantId
      AND existing.ClientId = onboarding.ClientId
      AND existing.StepCode = seed.StepCode
);
