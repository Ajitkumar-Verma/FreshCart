CREATE TABLE dbo.ReturnHistory
(
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_ReturnHistory_Id DEFAULT (NEWSEQUENTIALID()),
    InternalId BIGINT IDENTITY(1,1) NOT NULL,
    ReturnId UNIQUEIDENTIFIER NOT NULL,
    Status TINYINT NOT NULL,
    Note NVARCHAR(500) NULL,
    RefundId UNIQUEIDENTIFIER NULL,
    CreatedBy UNIQUEIDENTIFIER NULL,
    CreatedOn DATETIME2(7) NOT NULL CONSTRAINT DF_ReturnHistory_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CreatedDate DATE NOT NULL CONSTRAINT DF_ReturnHistory_CreatedDate DEFAULT (CONVERT(DATE, SYSUTCDATETIME())),
    UpdatedBy UNIQUEIDENTIFIER NULL,
    UpdatedOn DATETIME2(7) NULL,
    IsDeleted BIT NOT NULL CONSTRAINT DF_ReturnHistory_IsDeleted DEFAULT (0),
    DeletedBy UNIQUEIDENTIFIER NULL,
    DeletedAt DATETIME2(7) NULL,
    CONSTRAINT PK_ReturnHistory PRIMARY KEY NONCLUSTERED (Id),
    CONSTRAINT UQ_ReturnHistory_InternalId UNIQUE CLUSTERED (InternalId),
    CONSTRAINT FK_ReturnHistory_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_ReturnHistory_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_ReturnHistory_DeletedBy FOREIGN KEY (DeletedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_ReturnHistory_Return FOREIGN KEY (ReturnId) REFERENCES dbo.ReturnRequests(Id),
    CONSTRAINT FK_ReturnHistory_Refund FOREIGN KEY (RefundId) REFERENCES dbo.Refunds(Id)
);
GO
CREATE INDEX IX_ReturnHistory_Lookup ON dbo.ReturnHistory(ReturnId, CreatedOn) WHERE IsDeleted = 0;
