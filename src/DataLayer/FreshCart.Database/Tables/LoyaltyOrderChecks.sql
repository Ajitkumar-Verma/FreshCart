CREATE TABLE dbo.LoyaltyOrderChecks
(
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_LoyaltyOrderChecks_Id DEFAULT NEWSEQUENTIALID(),
    InternalId BIGINT IDENTITY(1,1) NOT NULL,
    OrderId UNIQUEIDENTIFIER NOT NULL,
    NextCheckOn DATETIME2(7) NOT NULL CONSTRAINT DF_LoyaltyOrderChecks_NextCheck DEFAULT SYSUTCDATETIME(),
    CreatedBy UNIQUEIDENTIFIER NULL,
    CreatedOn DATETIME2(7) NOT NULL CONSTRAINT DF_LoyaltyOrderChecks_CreatedOn DEFAULT SYSUTCDATETIME(),
    CreatedDate DATE NOT NULL CONSTRAINT DF_LoyaltyOrderChecks_CreatedDate DEFAULT CONVERT(DATE,SYSUTCDATETIME()),
    UpdatedBy UNIQUEIDENTIFIER NULL,
    UpdatedOn DATETIME2(7) NULL,
    IsDeleted BIT NOT NULL CONSTRAINT DF_LoyaltyOrderChecks_IsDeleted DEFAULT (0),
    DeletedBy UNIQUEIDENTIFIER NULL,
    DeletedAt DATETIME2(7) NULL,
    CONSTRAINT PK_LoyaltyOrderChecks PRIMARY KEY NONCLUSTERED(Id),
    CONSTRAINT UQ_LoyaltyOrderChecks_InternalId UNIQUE CLUSTERED(InternalId),
    CONSTRAINT FK_LoyaltyOrderChecks_CreatedBy FOREIGN KEY(CreatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_LoyaltyOrderChecks_UpdatedBy FOREIGN KEY(UpdatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_LoyaltyOrderChecks_DeletedBy FOREIGN KEY(DeletedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT UQ_LoyaltyOrderChecks_Order UNIQUE(OrderId),
    CONSTRAINT FK_LoyaltyOrderChecks_Order FOREIGN KEY(OrderId) REFERENCES dbo.Orders(Id)
);
GO
CREATE INDEX IX_LoyaltyOrderChecks_Due ON dbo.LoyaltyOrderChecks(NextCheckOn,OrderId);
