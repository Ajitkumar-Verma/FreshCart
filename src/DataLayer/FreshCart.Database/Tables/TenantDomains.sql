CREATE TABLE dbo.TenantDomains
(
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_TenantDomains_Id DEFAULT (NEWSEQUENTIALID()),
    InternalId BIGINT IDENTITY(1,1) NOT NULL,
    TenantId UNIQUEIDENTIFIER NOT NULL,
    HostName NVARCHAR(255) NOT NULL,
    IsPrimary BIT NOT NULL CONSTRAINT DF_TenantDomains_IsPrimary DEFAULT (0),
    CreatedBy UNIQUEIDENTIFIER NULL,
    CreatedOn DATETIME2(7) NOT NULL CONSTRAINT DF_TenantDomains_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CreatedDate DATE NOT NULL CONSTRAINT DF_TenantDomains_CreatedDate DEFAULT (CONVERT(date, SYSUTCDATETIME())),
    UpdatedBy UNIQUEIDENTIFIER NULL,
    UpdatedOn DATETIME2(7) NULL,
    IsDeleted BIT NOT NULL CONSTRAINT DF_TenantDomains_IsDeleted DEFAULT (0),
    DeletedBy UNIQUEIDENTIFIER NULL,
    DeletedAt DATETIME2(7) NULL,
    CONSTRAINT PK_TenantDomains PRIMARY KEY NONCLUSTERED (Id),
    CONSTRAINT UQ_TenantDomains_InternalId UNIQUE CLUSTERED (InternalId),
    CONSTRAINT UQ_TenantDomains_HostName UNIQUE (HostName),
    CONSTRAINT FK_TenantDomains_Tenants FOREIGN KEY (TenantId) REFERENCES dbo.Tenants(Id)
 );

GO
CREATE INDEX IX_TenantDomains_Tenant ON dbo.TenantDomains (TenantId, IsDeleted);
