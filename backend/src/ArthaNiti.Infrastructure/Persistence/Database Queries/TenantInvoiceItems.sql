
IF OBJECT_ID('TenantInvoiceItems', 'U') IS NULL
BEGIN
    CREATE TABLE TenantInvoiceItems
    (
        InvoiceItemId INT IDENTITY(1,1) PRIMARY KEY,

        InvoiceId INT NOT NULL,
        TenantId INT NOT NULL,

        SubscriptionPlanId INT NULL,

        ItemDescription VARCHAR(250) NOT NULL,

        Quantity DECIMAL(18,2) NOT NULL DEFAULT 1,
        UnitPrice DECIMAL(18,2) NOT NULL DEFAULT 0,

        Amount DECIMAL(18,2) NOT NULL DEFAULT 0,

        DiscountType INT NULL,
        DiscountValue DECIMAL(18,2) NOT NULL DEFAULT 0,
        DiscountAmount DECIMAL(18,2) NOT NULL DEFAULT 0,

        TaxableAmount DECIMAL(18,2) NOT NULL DEFAULT 0,

        TaxRate DECIMAL(5,2) NOT NULL DEFAULT 0,

        CGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        SGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        IGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,

        TotalTaxAmount DECIMAL(18,2) NOT NULL DEFAULT 0,

        TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,

        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,

       -- CONSTRAINT FK_TenantInvoiceItems_TenantInvoices
        --    FOREIGN KEY (InvoiceId)
          --  REFERENCES TenantInvoices(InvoiceId),

        CONSTRAINT CK_TenantInvoiceItems_Amounts
            CHECK (
                Quantity > 0 AND
                UnitPrice >= 0 AND
                Amount >= 0 AND
                DiscountAmount >= 0 AND
                TaxableAmount >= 0 AND
                TaxRate >= 0 AND
                TotalTaxAmount >= 0 AND
                TotalAmount >= 0
            )
    );
END;
