
IF OBJECT_ID('TenantPayments', 'U') IS NULL
BEGIN
    CREATE TABLE TenantPayments
    (
        PaymentId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        InvoiceId INT NOT NULL,

        PaymentNumber VARCHAR(50) NOT NULL,

        TransactionId VARCHAR(150) NULL,
        GatewayOrderId VARCHAR(150) NULL,

        PaymentGateway VARCHAR(50) NOT NULL,

        PaymentMethod INT NOT NULL DEFAULT 1,

        PaymentDate DATETIME NULL,

        Amount DECIMAL(18,2) NOT NULL DEFAULT 0,

        CurrencyCode VARCHAR(3) NOT NULL DEFAULT 'INR',

        Status INT NOT NULL DEFAULT 1,

        GatewayResponse VARCHAR(MAX) NULL,

        ReferenceNumber VARCHAR(100) NULL,

        Remarks VARCHAR(500) NULL,

        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,

        CONSTRAINT UQ_TenantPayments_PaymentNumber
            UNIQUE (TenantId, PaymentNumber),



        CONSTRAINT CK_TenantPayments_Amount
            CHECK (Amount > 0)
    );
END;

----TenantPayments   1 = Pending, 2 = Success, 3 = Failed, 4 = Refunded