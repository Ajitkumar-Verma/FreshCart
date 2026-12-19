CREATE TABLE dbo.UserTokens
(
    Id            UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_UserTokens_Id DEFAULT (NEWSEQUENTIALID()),
    InternalId    BIGINT IDENTITY(1,1) NOT NULL,
    UserId        UNIQUEIDENTIFIER NOT NULL,
    LoginProvider nvarchar(128) NOT NULL,
    Name          nvarchar(450) NOT NULL,
    Value         nvarchar(max) NULL,
    CreatedBy     UNIQUEIDENTIFIER NULL,
    CreatedOn     DATETIME2(7) NOT NULL CONSTRAINT DF_UserTokens_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CreatedDate   DATE NOT NULL CONSTRAINT DF_UserTokens_CreatedDate DEFAULT (CONVERT(date, SYSUTCDATETIME())),
    UpdatedBy     UNIQUEIDENTIFIER NULL,
    UpdatedOn     DATETIME2(7) NULL,
    IsDeleted     BIT NOT NULL CONSTRAINT DF_UserTokens_IsDeleted DEFAULT (0),
    DeletedBy     UNIQUEIDENTIFIER NULL,
    DeletedAt     DATETIME2(7) NULL,
    CONSTRAINT PK_UserTokens PRIMARY KEY NONCLUSTERED (Id),
    CONSTRAINT UQ_UserTokens_InternalId UNIQUE CLUSTERED (InternalId),
    CONSTRAINT UQ_UserTokens_Natural UNIQUE (UserId,LoginProvider,Name),
    CONSTRAINT FK_UserTokens_Users_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_UserTokens_Users_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_UserTokens_Users_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_UserTokens_Users_DeletedBy FOREIGN KEY (DeletedBy) REFERENCES dbo.Users(Id)
);

