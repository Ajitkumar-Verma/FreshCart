CREATE TABLE dbo.UserLogins
(
    Id                  UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_UserLogins_Id DEFAULT (NEWSEQUENTIALID()),
    InternalId          BIGINT IDENTITY(1,1) NOT NULL,
    LoginProvider       nvarchar(128) NOT NULL,
    ProviderKey         nvarchar(450) NOT NULL,
    ProviderDisplayName nvarchar(max) NULL,
    UserId              UNIQUEIDENTIFIER NOT NULL,
    CreatedBy           UNIQUEIDENTIFIER NULL,
    CreatedOn           DATETIME2(7) NOT NULL CONSTRAINT DF_UserLogins_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CreatedDate         DATE NOT NULL CONSTRAINT DF_UserLogins_CreatedDate DEFAULT (CONVERT(date, SYSUTCDATETIME())),
    UpdatedBy           UNIQUEIDENTIFIER NULL,
    UpdatedOn           DATETIME2(7) NULL,
    IsDeleted           BIT NOT NULL CONSTRAINT DF_UserLogins_IsDeleted DEFAULT (0),
    DeletedBy           UNIQUEIDENTIFIER NULL,
    DeletedAt           DATETIME2(7) NULL,
    CONSTRAINT PK_UserLogins PRIMARY KEY NONCLUSTERED (Id),
    CONSTRAINT UQ_UserLogins_InternalId UNIQUE CLUSTERED (InternalId),
    CONSTRAINT UQ_UserLogins_Natural UNIQUE (LoginProvider,ProviderKey),
    CONSTRAINT FK_UserLogins_Users_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_UserLogins_Users_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_UserLogins_Users_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_UserLogins_Users_DeletedBy FOREIGN KEY (DeletedBy) REFERENCES dbo.Users(Id)
);

