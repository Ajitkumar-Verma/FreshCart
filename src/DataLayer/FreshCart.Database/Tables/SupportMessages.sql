CREATE TABLE dbo.SupportMessages
(
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_SupportMessages_Id DEFAULT (NEWSEQUENTIALID()),
    InternalId BIGINT IDENTITY(1,1) NOT NULL,
    CaseId UNIQUEIDENTIFIER NOT NULL,
    AuthorUserId UNIQUEIDENTIFIER NOT NULL,
    AuthorName NVARCHAR(160) NOT NULL,
    AuthorRole NVARCHAR(40) NOT NULL,
    Body NVARCHAR(2000) NOT NULL,
    CreatedBy UNIQUEIDENTIFIER NULL,
    CreatedOn DATETIME2(7) NOT NULL CONSTRAINT DF_SupportMessages_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CreatedDate DATE NOT NULL CONSTRAINT DF_SupportMessages_CreatedDate DEFAULT (CONVERT(DATE, SYSUTCDATETIME())),
    UpdatedBy UNIQUEIDENTIFIER NULL,
    UpdatedOn DATETIME2(7) NULL,
    IsDeleted BIT NOT NULL CONSTRAINT DF_SupportMessages_IsDeleted DEFAULT (0),
    DeletedBy UNIQUEIDENTIFIER NULL,
    DeletedAt DATETIME2(7) NULL,
    CONSTRAINT PK_SupportMessages PRIMARY KEY NONCLUSTERED (Id),
    CONSTRAINT UQ_SupportMessages_InternalId UNIQUE CLUSTERED (InternalId),
    CONSTRAINT FK_SupportMessages_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_SupportMessages_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_SupportMessages_DeletedBy FOREIGN KEY (DeletedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_SupportMessages_Case FOREIGN KEY (CaseId) REFERENCES dbo.SupportCases(Id),
    CONSTRAINT FK_SupportMessages_Author FOREIGN KEY (AuthorUserId) REFERENCES dbo.AspNetUsers(Id)
);
GO
CREATE INDEX IX_SupportMessages_Lookup ON dbo.SupportMessages(CaseId, CreatedOn) WHERE IsDeleted = 0;
