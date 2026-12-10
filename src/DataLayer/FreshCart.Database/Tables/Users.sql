CREATE TABLE dbo.Users
(
    Id                   UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_Users_Id DEFAULT (NEWSEQUENTIALID()),
    InternalId           BIGINT IDENTITY(1,1) NOT NULL,
    UserName             nvarchar(256) NULL,
    NormalizedUserName   nvarchar(256) NULL,
    Email                nvarchar(256) NULL,
    NormalizedEmail      nvarchar(256) NULL,
    EmailConfirmed       bit NOT NULL DEFAULT 0,
    EmailVerificationVersion UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_Users_EmailVerificationVersion DEFAULT (NEWID()),
    PasswordHash         nvarchar(max) NULL,
    SecurityStamp        nvarchar(max) NULL,
    ConcurrencyStamp     nvarchar(max) NULL,
    PhoneNumber          nvarchar(max) NULL,
    PhoneNumberConfirmed bit NOT NULL DEFAULT 0,
    TwoFactorEnabled     bit NOT NULL DEFAULT 0,
    LockoutEnd           datetimeoffset NULL,
    LockoutEnabled       bit NOT NULL DEFAULT 0,
    AccessFailedCount    int NOT NULL DEFAULT 0,
    DisplayName          nvarchar(160) NULL,
    ProfilePicture       VARBINARY(MAX) NULL,
    ProfilePictureContentType VARCHAR(32) NULL,
    CreatedBy            UNIQUEIDENTIFIER NULL,
    CreatedOn            DATETIME2(7) NOT NULL CONSTRAINT DF_Users_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CreatedDate          DATE NOT NULL CONSTRAINT DF_Users_CreatedDate DEFAULT (CONVERT(date, SYSUTCDATETIME())),
    UpdatedBy            UNIQUEIDENTIFIER NULL,
    UpdatedOn            DATETIME2(7) NULL,
    IsDeleted            BIT NOT NULL CONSTRAINT DF_Users_IsDeleted DEFAULT (0),
    DeletedBy            UNIQUEIDENTIFIER NULL,
    DeletedAt            DATETIME2(7) NULL,
    CONSTRAINT PK_Users PRIMARY KEY NONCLUSTERED (Id),
    CONSTRAINT UQ_Users_InternalId UNIQUE CLUSTERED (InternalId),
    CONSTRAINT FK_Users_Users_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_Users_Users_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_Users_Users_DeletedBy FOREIGN KEY (DeletedBy) REFERENCES dbo.Users(Id)
);
GO

CREATE UNIQUE INDEX IX_Users_NormalizedEmail ON dbo.Users(NormalizedEmail) WHERE NormalizedEmail IS NOT NULL AND IsDeleted = 0;
GO

CREATE UNIQUE INDEX IX_Users_NormalizedUserName ON dbo.Users(NormalizedUserName) WHERE NormalizedUserName IS NOT NULL AND IsDeleted = 0;
GO
