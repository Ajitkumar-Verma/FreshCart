CREATE TABLE dbo.SupportCases
(
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_SupportCases_Id DEFAULT (NEWSEQUENTIALID()),
    InternalId BIGINT IDENTITY(1,1) NOT NULL,
    OrderId UNIQUEIDENTIFIER NOT NULL,
    ShopOrderId UNIQUEIDENTIFIER NULL,
    Subject NVARCHAR(200) NOT NULL,
    Status TINYINT NOT NULL CONSTRAINT DF_SupportCases_Status DEFAULT (0),
    CreatedBy UNIQUEIDENTIFIER NULL,
    CreatedOn DATETIME2(7) NOT NULL CONSTRAINT DF_SupportCases_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CreatedDate DATE NOT NULL CONSTRAINT DF_SupportCases_CreatedDate DEFAULT (CONVERT(DATE, SYSUTCDATETIME())),
    UpdatedBy UNIQUEIDENTIFIER NULL,
    UpdatedOn DATETIME2(7) NULL,
    IsDeleted BIT NOT NULL CONSTRAINT DF_SupportCases_IsDeleted DEFAULT (0),
    DeletedBy UNIQUEIDENTIFIER NULL,
    DeletedAt DATETIME2(7) NULL,
    CONSTRAINT PK_SupportCases PRIMARY KEY NONCLUSTERED (Id),
    CONSTRAINT UQ_SupportCases_InternalId UNIQUE CLUSTERED (InternalId),
    CONSTRAINT FK_SupportCases_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_SupportCases_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_SupportCases_DeletedBy FOREIGN KEY (DeletedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_SupportCases_Order FOREIGN KEY (OrderId) REFERENCES dbo.Orders(Id),
    CONSTRAINT FK_SupportCases_ShopOrder FOREIGN KEY (ShopOrderId) REFERENCES dbo.ShopOrders(Id),
    CONSTRAINT CK_SupportCases_Status CHECK (Status IN (0, 1))
);
GO
CREATE INDEX IX_SupportCases_Lookup ON dbo.SupportCases(OrderId, CreatedOn) WHERE IsDeleted = 0;
