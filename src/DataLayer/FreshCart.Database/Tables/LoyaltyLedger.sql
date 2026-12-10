CREATE TABLE dbo.LoyaltyLedger
(
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_LoyaltyLedger_Id DEFAULT NEWSEQUENTIALID(),
    InternalId BIGINT IDENTITY(1,1) NOT NULL,
    UserId UNIQUEIDENTIFIER NOT NULL,
    OrderId UNIQUEIDENTIFIER NOT NULL,
    OrderNumber NVARCHAR(32) NOT NULL,
    Kind TINYINT NOT NULL,
    Points INT NOT NULL,
    NoteCode NVARCHAR(80) NOT NULL,
    CreatedBy UNIQUEIDENTIFIER NULL,
    CreatedOn DATETIME2(7) NOT NULL CONSTRAINT DF_LoyaltyLedger_CreatedOn DEFAULT SYSUTCDATETIME(),
    CreatedDate DATE NOT NULL CONSTRAINT DF_LoyaltyLedger_CreatedDate DEFAULT CONVERT(DATE,SYSUTCDATETIME()),
    UpdatedBy UNIQUEIDENTIFIER NULL,
    UpdatedOn DATETIME2(7) NULL,
    IsDeleted BIT NOT NULL CONSTRAINT DF_LoyaltyLedger_IsDeleted DEFAULT (0),
    DeletedBy UNIQUEIDENTIFIER NULL,
    DeletedAt DATETIME2(7) NULL,
    CONSTRAINT PK_LoyaltyLedger PRIMARY KEY NONCLUSTERED(Id),
    CONSTRAINT UQ_LoyaltyLedger_InternalId UNIQUE CLUSTERED(InternalId),
    CONSTRAINT FK_LoyaltyLedger_CreatedBy FOREIGN KEY(CreatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_LoyaltyLedger_UpdatedBy FOREIGN KEY(UpdatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_LoyaltyLedger_DeletedBy FOREIGN KEY(DeletedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT CK_LoyaltyLedger_Kind CHECK(Kind BETWEEN 1 AND 3),
    CONSTRAINT CK_LoyaltyLedger_Points CHECK(Points<>0),
    CONSTRAINT FK_LoyaltyLedger_User FOREIGN KEY(UserId) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_LoyaltyLedger_Order FOREIGN KEY(OrderId) REFERENCES dbo.Orders(Id)
);
GO
CREATE INDEX IX_LoyaltyLedger_User ON dbo.LoyaltyLedger(UserId,CreatedOn) INCLUDE(Points,OrderId,Kind);
GO
CREATE INDEX IX_LoyaltyLedger_Order ON dbo.LoyaltyLedger(OrderId,Kind) INCLUDE(Points);
GO
CREATE UNIQUE INDEX UX_LoyaltyLedger_Redemption ON dbo.LoyaltyLedger(OrderId) WHERE Kind=2;
