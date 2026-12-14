
-- ============================================================
-- 13. SubscriptionFeatures
--
-- FeatureType:
-- 1 = Boolean Feature
-- 2 = Numeric Limit
-- 3 = Configuration Value
--
-- Examples:
-- MAX_USERS
-- MAX_CLIENTS
-- STORAGE_MB
-- GST_MODULE
-- WHATSAPP_INTEGRATION
-- API_ACCESS
-- ============================================================

IF OBJECT_ID('SubscriptionFeatures', 'U') IS NULL
BEGIN
    CREATE TABLE SubscriptionFeatures
    (
        SubscriptionFeatureId INT IDENTITY(1,1) PRIMARY KEY,

        Code VARCHAR(100) NOT NULL,
        Name VARCHAR(150) NOT NULL,
        Description VARCHAR(500) NULL,

        ModuleCode VARCHAR(100) NOT NULL,
        PluginCode VARCHAR(100) NULL,

        FeatureType INT NOT NULL DEFAULT 1,

        Unit VARCHAR(50) NULL,
        DefaultValue VARCHAR(500) NULL,

        DisplayOrder INT NOT NULL DEFAULT 0,

        IsVisible BIT NOT NULL DEFAULT 1,
        IsSystemFeature BIT NOT NULL DEFAULT 0,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,

        CONSTRAINT UQ_SubscriptionFeatures_Code UNIQUE (Code),
        CONSTRAINT CK_SubscriptionFeatures_FeatureType CHECK (FeatureType IN (1, 2, 3))
    );
END;
