CREATE TABLE dbo.OrderDisputes
(
    TenantId UNIQUEIDENTIFIER NULL,
    Id             UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_OrderDisputes_Id DEFAULT (NEWSEQUENTIALID()),
    InternalId     BIGINT IDENTITY(1,1) NOT NULL,
    OrderId        UNIQUEIDENTIFIER NOT NULL,
    RaisedByUserId UNIQUEIDENTIFIER NOT NULL,
    Reason         NVARCHAR(500) NOT NULL,
    Status         TINYINT NOT NULL CONSTRAINT DF_OrderDisputes_Status DEFAULT (0),
    Resolution     NVARCHAR(1000) NULL,
    ResolvedBy     UNIQUEIDENTIFIER NULL,
    ResolvedOn     DATETIME2(7) NULL,
    CreatedBy      UNIQUEIDENTIFIER NULL,
    CreatedOn      DATETIME2(7) NOT NULL CONSTRAINT DF_OrderDisputes_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CreatedDate    DATE NOT NULL CONSTRAINT DF_OrderDisputes_CreatedDate DEFAULT (CONVERT(DATE, SYSUTCDATETIME())),
    UpdatedBy      UNIQUEIDENTIFIER NULL,
    UpdatedOn      DATETIME2(7) NULL,
    IsDeleted      BIT NOT NULL CONSTRAINT DF_OrderDisputes_IsDeleted DEFAULT (0),
    DeletedBy      UNIQUEIDENTIFIER NULL,
    DeletedAt      DATETIME2(7) NULL,
    CONSTRAINT CK_OrderDisputes_Status CHECK (Status BETWEEN 0 AND 3),
    CONSTRAINT PK_OrderDisputes PRIMARY KEY NONCLUSTERED (Id),
    CONSTRAINT FK_OrderDisputes_Tenants_TenantId FOREIGN KEY (TenantId) REFERENCES dbo.Tenants(Id),
    CONSTRAINT UQ_OrderDisputes_InternalId UNIQUE CLUSTERED (InternalId),
    CONSTRAINT FK_OrderDisputes_Orders_OrderId FOREIGN KEY (OrderId) REFERENCES dbo.Orders(Id),
    CONSTRAINT FK_OrderDisputes_AspNetUsers_RaisedBy FOREIGN KEY (RaisedByUserId) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_OrderDisputes_AspNetUsers_ResolvedBy FOREIGN KEY (ResolvedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_OrderDisputes_AspNetUsers_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_OrderDisputes_AspNetUsers_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_OrderDisputes_AspNetUsers_DeletedBy FOREIGN KEY (DeletedBy) REFERENCES dbo.AspNetUsers(Id)
);
GO

CREATE UNIQUE INDEX UX_OrderDisputes_Order_User_Active
    ON dbo.OrderDisputes(OrderId, RaisedByUserId)
    WHERE IsDeleted = 0;

GO
CREATE INDEX IX_OrderDisputes_Status_CreatedOn
    ON dbo.OrderDisputes(Status, CreatedOn DESC)
    WHERE IsDeleted = 0;
