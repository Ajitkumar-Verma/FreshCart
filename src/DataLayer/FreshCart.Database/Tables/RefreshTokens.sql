CREATE TABLE dbo.RefreshTokens
(
    TenantId UNIQUEIDENTIFIER NULL,
    Id            UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_RefreshTokens_Id DEFAULT (NEWSEQUENTIALID()),
    InternalId    BIGINT IDENTITY(1,1) NOT NULL,
    UserId        UNIQUEIDENTIFIER NOT NULL,
    TokenHash     CHAR(64) NOT NULL,
    TokenFamilyId UNIQUEIDENTIFIER NOT NULL,
    ExpiresAt     DATETIME2(7) NOT NULL,
    RevokedAt     DATETIME2(7) NULL,
    CreatedBy     UNIQUEIDENTIFIER NULL,
    CreatedOn     DATETIME2(7) NOT NULL CONSTRAINT DF_RefreshTokens_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CreatedDate   DATE NOT NULL CONSTRAINT DF_RefreshTokens_CreatedDate DEFAULT (CONVERT(DATE, SYSUTCDATETIME())),
    UpdatedBy     UNIQUEIDENTIFIER NULL,
    UpdatedOn     DATETIME2(7) NULL,
    IsDeleted     BIT NOT NULL CONSTRAINT DF_RefreshTokens_IsDeleted DEFAULT (0),
    DeletedBy     UNIQUEIDENTIFIER NULL,
    DeletedAt     DATETIME2(7) NULL,
    CONSTRAINT PK_RefreshTokens PRIMARY KEY NONCLUSTERED (Id),
    CONSTRAINT FK_RefreshTokens_Tenants_TenantId FOREIGN KEY (TenantId) REFERENCES dbo.Tenants(Id),
    CONSTRAINT UQ_RefreshTokens_InternalId UNIQUE CLUSTERED (InternalId),
    CONSTRAINT UQ_RefreshTokens_TokenHash UNIQUE (TokenHash),
    CONSTRAINT FK_RefreshTokens_AspNetUsers_UserId FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_RefreshTokens_AspNetUsers_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_RefreshTokens_AspNetUsers_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_RefreshTokens_AspNetUsers_DeletedBy FOREIGN KEY (DeletedBy) REFERENCES dbo.AspNetUsers(Id)
);
GO

CREATE INDEX IX_RefreshTokens_User_Active
    ON dbo.RefreshTokens(UserId, ExpiresAt)
    WHERE IsDeleted = 0 AND RevokedAt IS NULL;
