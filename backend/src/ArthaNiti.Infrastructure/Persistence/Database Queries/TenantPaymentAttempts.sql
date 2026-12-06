
IF OBJECT_ID('TenantPaymentAttempts', 'U') IS NULL
BEGIN
    CREATE TABLE TenantPaymentAttempts
    (
        PaymentAttemptId INT IDENTITY(1,1) PRIMARY KEY,

        TenantId INT NOT NULL,
        InvoiceId INT NOT NULL,
        PaymentId INT NULL,

        AttemptNumber INT NOT NULL DEFAULT 1,

        PaymentGateway VARCHAR(50) NOT NULL,

        GatewayOrderId VARCHAR(150) NULL,
        TransactionId VARCHAR(150) NULL,

        Amount DECIMAL(18,2) NOT NULL DEFAULT 0,

        PaymentMethod INT NULL,

        AttemptDate DATETIME NOT NULL DEFAULT GETDATE(),

        Status INT NOT NULL DEFAULT 1,

        FailureCode VARCHAR(100) NULL,
        FailureMessage VARCHAR(500) NULL,

        NextRetryAt DATETIME NULL,

        IsRetryable BIT NOT NULL DEFAULT 0,

        GatewayResponse VARCHAR(MAX) NULL,

        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,
        UpdatedBy VARCHAR(450) NULL,

      --  CONSTRAINT FK_TenantPaymentAttempts_TenantInvoices
       --     FOREIGN KEY (InvoiceId)
        --    REFERENCES TenantInvoices(InvoiceId),

       -- CONSTRAINT FK_TenantPaymentAttempts_TenantPayments
          --  FOREIGN KEY (PaymentId)
          --  REFERENCES TenantPayments(PaymentId),

        CONSTRAINT UQ_TenantPaymentAttempts_InvoiceAttempt
            UNIQUE (InvoiceId, AttemptNumber),

        CONSTRAINT CK_TenantPaymentAttempts_Amount
            CHECK (Amount > 0),

        CONSTRAINT CK_TenantPaymentAttempts_AttemptNumber
            CHECK (AttemptNumber > 0)
    );
END;


---TenantPaymentAttempts   1 = Pending, 2 = Success, 3 = Failed
