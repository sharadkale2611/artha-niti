
IF OBJECT_ID('TenantInvoices', 'U') IS NULL
BEGIN
    CREATE TABLE TenantInvoices
    (
        InvoiceId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        SubscriptionId INT NULL,

        InvoiceNumber VARCHAR(50) NOT NULL,

        BillingPeriodStart DATE NOT NULL,
        BillingPeriodEnd DATE NOT NULL,

        InvoiceDate DATE NOT NULL DEFAULT GETDATE(),
        DueDate DATE NOT NULL,

        SubTotal DECIMAL(18,2) NOT NULL DEFAULT 0,
        DiscountAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        TaxableAmount DECIMAL(18,2) NOT NULL DEFAULT 0,

        CGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        SGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        IGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,

        TotalTaxAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        GrandTotal DECIMAL(18,2) NOT NULL DEFAULT 0,

        PaidAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        BalanceAmount DECIMAL(18,2) NOT NULL DEFAULT 0,

        CurrencyCode VARCHAR(3) NOT NULL DEFAULT 'INR',

        Status INT NOT NULL DEFAULT 1,

        Notes VARCHAR(500) NULL,
        InvoicePdfUrl VARCHAR(500) NULL,

        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,

        CONSTRAINT UQ_TenantInvoices_InvoiceNumber
            UNIQUE (TenantId, InvoiceNumber),

        CONSTRAINT CK_TenantInvoices_Amounts
            CHECK (
                SubTotal >= 0 AND
                DiscountAmount >= 0 AND
                TaxableAmount >= 0 AND
                TotalTaxAmount >= 0 AND
                GrandTotal >= 0 AND
                PaidAmount >= 0 AND
                BalanceAmount >= 0
            ),

        CONSTRAINT CK_TenantInvoices_BillingPeriod
            CHECK (BillingPeriodEnd >= BillingPeriodStart)
    );
END;


-----TenantInvoices   1 = Draft, 2 = Pending, 3 = Paid, 4 = Overdue, 5 = Cancelled

