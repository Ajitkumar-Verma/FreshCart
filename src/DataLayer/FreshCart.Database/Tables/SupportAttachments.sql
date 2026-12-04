CREATE TABLE dbo.SupportAttachments
(
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_SupportAttachments_Id DEFAULT (NEWSEQUENTIALID()),
    InternalId BIGINT IDENTITY(1,1) NOT NULL,
    CaseId UNIQUEIDENTIFIER NOT NULL,
    MessageId UNIQUEIDENTIFIER NOT NULL,
    FileName NVARCHAR(100) NOT NULL,
    ContentType NVARCHAR(100) NOT NULL,
    Content VARBINARY(MAX) NOT NULL,
    CreatedBy UNIQUEIDENTIFIER NULL,
    CreatedOn DATETIME2(7) NOT NULL CONSTRAINT DF_SupportAttachments_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CreatedDate DATE NOT NULL CONSTRAINT DF_SupportAttachments_CreatedDate DEFAULT (CONVERT(DATE, SYSUTCDATETIME())),
    UpdatedBy UNIQUEIDENTIFIER NULL,
    UpdatedOn DATETIME2(7) NULL,
    IsDeleted BIT NOT NULL CONSTRAINT DF_SupportAttachments_IsDeleted DEFAULT (0),
    DeletedBy UNIQUEIDENTIFIER NULL,
    DeletedAt DATETIME2(7) NULL,
    CONSTRAINT PK_SupportAttachments PRIMARY KEY NONCLUSTERED (Id),
    CONSTRAINT UQ_SupportAttachments_InternalId UNIQUE CLUSTERED (InternalId),
    CONSTRAINT FK_SupportAttachments_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_SupportAttachments_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_SupportAttachments_DeletedBy FOREIGN KEY (DeletedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_SupportAttachments_Case FOREIGN KEY (CaseId) REFERENCES dbo.SupportCases(Id),
    CONSTRAINT FK_SupportAttachments_Message FOREIGN KEY (MessageId) REFERENCES dbo.SupportMessages(Id),
    CONSTRAINT CK_SupportAttachments_Size CHECK (DATALENGTH(Content) BETWEEN 1 AND 5242880)
);
GO
CREATE INDEX IX_SupportAttachments_Lookup ON dbo.SupportAttachments(CaseId, CreatedOn) WHERE IsDeleted = 0;
