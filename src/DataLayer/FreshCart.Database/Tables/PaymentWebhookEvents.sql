CREATE TABLE dbo.PaymentWebhookEvents
(
    Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID(),
    InternalId BIGINT IDENTITY(1,1) NOT NULL,
    EventId NVARCHAR(128) COLLATE Latin1_General_100_BIN2 NOT NULL,
    BodyHash CHAR(64) NOT NULL,
    OrderId UNIQUEIDENTIFIER NOT NULL,
    CreatedBy UNIQUEIDENTIFIER NULL,
    CreatedOn DATETIME2(7) NOT NULL DEFAULT SYSUTCDATETIME(),
    CreatedDate DATE NOT NULL DEFAULT CONVERT(date, SYSUTCDATETIME()),
    UpdatedBy UNIQUEIDENTIFIER NULL,
    UpdatedOn DATETIME2(7) NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeletedBy UNIQUEIDENTIFIER NULL,
    DeletedAt DATETIME2(7) NULL,
    CONSTRAINT PK_PaymentWebhookEvents PRIMARY KEY NONCLUSTERED (Id),
    CONSTRAINT UQ_PaymentWebhookEvents_InternalId UNIQUE CLUSTERED (InternalId),
    CONSTRAINT FK_PaymentWebhookEvents_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_PaymentWebhookEvents_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_PaymentWebhookEvents_DeletedBy FOREIGN KEY (DeletedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT UQ_PaymentWebhookEvents_Event UNIQUE (EventId),
    CONSTRAINT FK_PaymentWebhookEvents_Order FOREIGN KEY (OrderId) REFERENCES dbo.Orders(Id)
);
