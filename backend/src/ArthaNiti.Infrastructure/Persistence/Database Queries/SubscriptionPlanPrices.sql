-- 15. SubscriptionPlanPrices
--
-- BillingCycle:
-- 1 = Monthly
-- 2 = Quarterly
-- 3 = Half Yearly
-- 4 = Yearly
-- 5 = Lifetime
--
-- CurrencyCode:
-- INR, USD, EUR, GBP
--
-- Price versions are maintained using EffectiveFrom.
-- ============================================================

IF OBJECT_ID('SubscriptionPlanPrices', 'U') IS NULL
BEGIN
    CREATE TABLE SubscriptionPlanPrices
    (
        SubscriptionPlanPriceId INT IDENTITY(1,1) PRIMARY KEY,

        SubscriptionPlanId INT NOT NULL,

        BillingCycle INT NOT NULL DEFAULT 1,

        CurrencyCode VARCHAR(3) NOT NULL DEFAULT 'INR',

        OriginalPrice DECIMAL(18,2) NOT NULL DEFAULT 0,
        SellingPrice DECIMAL(18,2) NOT NULL DEFAULT 0,
        SetupFee DECIMAL(18,2) NOT NULL DEFAULT 0,

        TaxPercentage DECIMAL(5,2) NOT NULL DEFAULT 0,
        IsTaxInclusive BIT NOT NULL DEFAULT 0,

        EffectiveFrom DATETIME NOT NULL DEFAULT GETDATE(),
        EffectiveTo DATETIME NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,

        CONSTRAINT UQ_SubscriptionPlanPrices_Version UNIQUE (SubscriptionPlanId, BillingCycle, CurrencyCode, EffectiveFrom),
        CONSTRAINT CK_SubscriptionPlanPrices_BillingCycle CHECK (BillingCycle IN (1, 2, 3, 4, 5)),
        CONSTRAINT CK_SubscriptionPlanPrices_Amounts CHECK (OriginalPrice >= 0 AND SellingPrice >= 0 AND SetupFee >= 0),
        CONSTRAINT CK_SubscriptionPlanPrices_Tax CHECK (TaxPercentage >= 0 AND TaxPercentage <= 100),
        CONSTRAINT CK_SubscriptionPlanPrices_Dates CHECK (EffectiveTo IS NULL OR EffectiveTo > EffectiveFrom)
    );
END;
