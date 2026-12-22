IF OBJECT_ID('GSTTransactions', 'U') IS NULL
BEGIN
    CREATE TABLE GSTTransactions
    (
        GSTTransactionId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        ClientId INT NOT NULL,
        GSTRegistrationId INT NOT NULL,
        GSTLocationId INT NULL,

        TransactionNumber VARCHAR(100) NOT NULL,
        TransactionType VARCHAR(30) NOT NULL,

        TransactionDate DATE NOT NULL,
        DueDate DATE NULL,

        PartyName VARCHAR(200) NOT NULL,
        PartyGSTIN VARCHAR(15) NULL,
        PartyEmail VARCHAR(150) NULL,
        PartyMobile VARCHAR(20) NULL,

        BillingAddress NVARCHAR(500) NULL,
        ShippingAddress NVARCHAR(500) NULL,

        PlaceOfSupplyStateId INT NULL,
        SupplyType VARCHAR(30) NULL,
        ReverseCharge BIT NOT NULL DEFAULT 0,

        OriginalTransactionId INT NULL,
        Reason VARCHAR(500) NULL,

        EWayBillNumber VARCHAR(12) NULL,
        EInvoiceIRN VARCHAR(64) NULL,

        TaxableAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        IGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        CGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        SGSTAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        CESSAmount DECIMAL(18,2) NOT NULL DEFAULT 0,

        DiscountAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        RoundOffAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,

        ITCEligibility VARCHAR(30) NULL,
        PaymentStatus VARCHAR(30) NULL,

        TransactionStatus VARCHAR(30) NOT NULL DEFAULT 'Draft',

        Notes VARCHAR(1000) NULL,

        IsActive BIT NOT NULL DEFAULT 1,
        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,

        CONSTRAINT CK_GSTTransactions_Amounts
            CHECK (
                TaxableAmount >= 0 AND
                IGSTAmount >= 0 AND
                CGSTAmount >= 0 AND
                SGSTAmount >= 0 AND
                CESSAmount >= 0 AND
                DiscountAmount >= 0 AND
                TotalAmount >= 0
            ),

        CONSTRAINT CK_GSTTransactions_DueDate
            CHECK (
                DueDate IS NULL OR
                DueDate >= TransactionDate
            ),

        CONSTRAINT CK_GSTTransactions_TransactionType
            CHECK (
                TransactionType IN (
                    'Sales',
                    'Purchase',
                    'CreditNote',
                    'DebitNote'
                )
            ),

        CONSTRAINT CK_GSTTransactions_TransactionStatus
            CHECK (
                TransactionStatus IN (
                    'Draft',
                    'Pending',
                    'Completed',
                    'Filed',
                    'Cancelled'
                )
            )
    );

    CREATE INDEX IX_GSTTransactions_TenantId
        ON GSTTransactions(TenantId);

    CREATE INDEX IX_GSTTransactions_ClientId
        ON GSTTransactions(TenantId, ClientId);

    CREATE INDEX IX_GSTTransactions_Registration
        ON GSTTransactions(TenantId, GSTRegistrationId);

    CREATE INDEX IX_GSTTransactions_TransactionDate
        ON GSTTransactions(TenantId, TransactionDate);
END;


-- TransactionType:
-- Sales, Purchase, CreditNote, DebitNote

-- SupplyType:
-- B2B, B2C, Export, SEZ

-- TransactionStatus:
-- Draft, Pending, Completed, Filed, Cancelled

-- PaymentStatus:
-- Unpaid, PartiallyPaid, Paid

-- ITCEligibility:
-- Eligible, Ineligible, Partial, NotApplicable