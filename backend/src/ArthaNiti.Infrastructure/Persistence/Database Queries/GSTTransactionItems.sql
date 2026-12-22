IF OBJECT_ID('GSTTransactionItems', 'U') IS NULL
BEGIN
    CREATE TABLE GSTTransactionItems
    (
        GSTTransactionItemId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        GSTTransactionId INT NOT NULL,

        TaxGroupId INT NULL,

        ItemDescription VARCHAR(250) NOT NULL,
        HSN_SAC VARCHAR(20) NULL,

        Quantity DECIMAL(18,3) NOT NULL DEFAULT 1,
        Unit VARCHAR(30) NULL,

        Rate DECIMAL(18,2) NOT NULL DEFAULT 0,
        DiscountAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        TaxableValue DECIMAL(18,2) NOT NULL DEFAULT 0,

        GSTRate DECIMAL(8,2) NOT NULL DEFAULT 0,

        IGSTRate DECIMAL(8,2) NOT NULL DEFAULT 0,
        CGSTRate DECIMAL(8,2) NOT NULL DEFAULT 0,
        SGSTRate DECIMAL(8,2) NOT NULL DEFAULT 0,
        CESSRate DECIMAL(8,2) NOT NULL DEFAULT 0,

        IGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        CGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        SGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        CESSAmount DECIMAL(18,2) NOT NULL DEFAULT 0,

        TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,

        CONSTRAINT CK_GSTTransactionItems_Quantity
            CHECK (Quantity > 0),

        CONSTRAINT CK_GSTTransactionItems_Amounts
            CHECK (
                Rate >= 0 AND
                DiscountAmount >= 0 AND
                TaxableValue >= 0 AND
                IGSTAmount >= 0 AND
                CGSTAmount >= 0 AND
                SGSTAmount >= 0 AND
                CESSAmount >= 0 AND
                TotalAmount >= 0
            ),

        CONSTRAINT CK_GSTTransactionItems_TaxRates
            CHECK (
                GSTRate >= 0 AND
                IGSTRate >= 0 AND
                CGSTRate >= 0 AND
                SGSTRate >= 0 AND
                CESSRate >= 0
            ),

        CONSTRAINT CK_GSTTransactionItems_Discount
            CHECK (
                DiscountAmount <= (Quantity * Rate)
            )
    );

    CREATE INDEX IX_GSTTransactionItems_TransactionId
        ON GSTTransactionItems(TenantId, GSTTransactionId);

    CREATE INDEX IX_GSTTransactionItems_TaxGroupId
        ON GSTTransactionItems(TenantId, TaxGroupId);
END;