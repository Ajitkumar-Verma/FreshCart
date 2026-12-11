CREATE TABLE dbo.UserClaims
(
    Id          UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_UserClaims_Id DEFAULT (NEWSEQUENTIALID()),
    InternalId  BIGINT IDENTITY(1,1) NOT NULL,
    UserId      UNIQUEIDENTIFIER NOT NULL,
    ClaimType   nvarchar(max) NULL,
    ClaimValue  nvarchar(max) NULL,
    CreatedBy   UNIQUEIDENTIFIER NULL,
    CreatedOn   DATETIME2(7) NOT NULL CONSTRAINT DF_UserClaims_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CreatedDate DATE NOT NULL CONSTRAINT DF_UserClaims_CreatedDate DEFAULT (CONVERT(date, SYSUTCDATETIME())),
    UpdatedBy   UNIQUEIDENTIFIER NULL,
    UpdatedOn   DATETIME2(7) NULL,
    IsDeleted   BIT NOT NULL CONSTRAINT DF_UserClaims_IsDeleted DEFAULT (0),
    DeletedBy   UNIQUEIDENTIFIER NULL,
    DeletedAt   DATETIME2(7) NULL,
    CONSTRAINT PK_UserClaims PRIMARY KEY NONCLUSTERED (Id),
    CONSTRAINT UQ_UserClaims_InternalId UNIQUE CLUSTERED (InternalId),
    CONSTRAINT FK_UserClaims_Users_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_UserClaims_Users_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_UserClaims_Users_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_UserClaims_Users_DeletedBy FOREIGN KEY (DeletedBy) REFERENCES dbo.Users(Id)
);

