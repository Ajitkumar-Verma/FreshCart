CREATE TABLE dbo.ReturnRequests
(
    Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID(),
    InternalId BIGINT IDENTITY(1,1) NOT NULL,
    OrderId UNIQUEIDENTIFIER NOT NULL,
    ShopOrderId UNIQUEIDENTIFIER NOT NULL,
    OrderItemId UNIQUEIDENTIFIER NOT NULL,
    Quantity DECIMAL(10,3) NOT NULL CHECK (Quantity>0),
    EstimatedRefund DECIMAL(12,2) NOT NULL CHECK (EstimatedRefund>=0),
    Reason NVARCHAR(500) NOT NULL,
    Status TINYINT NOT NULL DEFAULT 0,
    Note NVARCHAR(500) NULL,
    RefundId UNIQUEIDENTIFIER NULL,
    CreatedBy UNIQUEIDENTIFIER NULL,
    CreatedOn DATETIME2(7) NOT NULL DEFAULT SYSUTCDATETIME(),
    CreatedDate DATE NOT NULL DEFAULT CONVERT(date,SYSUTCDATETIME()),
    UpdatedBy UNIQUEIDENTIFIER NULL,
    UpdatedOn DATETIME2(7) NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeletedBy UNIQUEIDENTIFIER NULL,
    DeletedAt DATETIME2(7) NULL,
    CONSTRAINT PK_ReturnRequests PRIMARY KEY NONCLUSTERED (Id),
    CONSTRAINT UQ_ReturnRequests_InternalId UNIQUE CLUSTERED (InternalId),
    CONSTRAINT FK_ReturnRequests_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_ReturnRequests_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_ReturnRequests_DeletedBy FOREIGN KEY (DeletedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_ReturnRequests_Order FOREIGN KEY (OrderId) REFERENCES dbo.Orders(Id),
    CONSTRAINT FK_ReturnRequests_ShopOrder FOREIGN KEY (ShopOrderId) REFERENCES dbo.ShopOrders(Id),
    CONSTRAINT FK_ReturnRequests_Item FOREIGN KEY (OrderItemId) REFERENCES dbo.OrderItems(Id),
    CONSTRAINT FK_ReturnRequests_Refund FOREIGN KEY (RefundId) REFERENCES dbo.Refunds(Id)
);
GO
CREATE INDEX IX_ReturnRequests_OrderItem ON dbo.ReturnRequests(OrderItemId, Status);
