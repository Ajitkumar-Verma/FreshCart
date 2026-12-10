CREATE TABLE dbo.OrderEmails
(
    Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID(),
    InternalId BIGINT IDENTITY(1,1) NOT NULL,
    OrderId UNIQUEIDENTIFIER NOT NULL,
    UserId UNIQUEIDENTIFIER NOT NULL,
    Recipient NVARCHAR(256) NOT NULL,
    Title NVARCHAR(160) NOT NULL,
    Message NVARCHAR(1000) NOT NULL,
    Status TINYINT NOT NULL DEFAULT 0,
    Attempts INT NOT NULL DEFAULT 0,
    ManualRetryCount INT NOT NULL DEFAULT 0,
    LastManualRetryBy UNIQUEIDENTIFIER NULL,
    LastManualRetryOn DATETIME2(7) NULL,
    NextAttemptAt DATETIME2(7) NOT NULL DEFAULT SYSUTCDATETIME(),
    LeaseToken UNIQUEIDENTIFIER NULL,
    LeaseUntil DATETIME2(7) NULL,
    SentAt DATETIME2(7) NULL,
    CreatedBy UNIQUEIDENTIFIER NULL,
    CreatedOn DATETIME2(7) NOT NULL DEFAULT SYSUTCDATETIME(),
    CreatedDate DATE NOT NULL DEFAULT CONVERT(date, SYSUTCDATETIME()),
    UpdatedBy UNIQUEIDENTIFIER NULL,
    UpdatedOn DATETIME2(7) NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeletedBy UNIQUEIDENTIFIER NULL,
    DeletedAt DATETIME2(7) NULL,
    CONSTRAINT PK_OrderEmails PRIMARY KEY NONCLUSTERED (Id),
    CONSTRAINT UQ_OrderEmails_InternalId UNIQUE CLUSTERED (InternalId),
    CONSTRAINT FK_OrderEmails_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_OrderEmails_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_OrderEmails_LastManualRetryBy FOREIGN KEY (LastManualRetryBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_OrderEmails_DeletedBy FOREIGN KEY (DeletedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_OrderEmails_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders(Id),
    CONSTRAINT FK_OrderEmails_User FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT CK_OrderEmails_Status CHECK (Status BETWEEN 0 AND 3)
);
GO
CREATE INDEX IX_OrderEmails_Delivery ON dbo.OrderEmails(Status, NextAttemptAt) INCLUDE (OrderId, LeaseUntil);
GO
CREATE INDEX IX_OrderEmails_OrderSequence ON dbo.OrderEmails(OrderId, InternalId) INCLUDE (Status, IsDeleted);

