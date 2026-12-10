CREATE TABLE dbo.Roles
(
    Id               UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_Roles_Id DEFAULT (NEWSEQUENTIALID()),
    InternalId       BIGINT IDENTITY(1,1) NOT NULL,
    Name             nvarchar(256) NULL,
    NormalizedName   nvarchar(256) NULL,
    ConcurrencyStamp nvarchar(max) NULL,
    CreatedBy        UNIQUEIDENTIFIER NULL,
    CreatedOn        DATETIME2(7) NOT NULL CONSTRAINT DF_Roles_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CreatedDate      DATE NOT NULL CONSTRAINT DF_Roles_CreatedDate DEFAULT (CONVERT(date, SYSUTCDATETIME())),
    UpdatedBy        UNIQUEIDENTIFIER NULL,
    UpdatedOn        DATETIME2(7) NULL,
    IsDeleted        BIT NOT NULL CONSTRAINT DF_Roles_IsDeleted DEFAULT (0),
    DeletedBy        UNIQUEIDENTIFIER NULL,
    DeletedAt        DATETIME2(7) NULL,
    CONSTRAINT PK_Roles PRIMARY KEY NONCLUSTERED (Id),
    CONSTRAINT UQ_Roles_InternalId UNIQUE CLUSTERED (InternalId),
    CONSTRAINT FK_Roles_Users_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_Roles_Users_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_Roles_Users_DeletedBy FOREIGN KEY (DeletedBy) REFERENCES dbo.Users(Id)
);
GO

CREATE UNIQUE INDEX IX_Roles_NormalizedName ON dbo.Roles(NormalizedName) WHERE NormalizedName IS NOT NULL;

