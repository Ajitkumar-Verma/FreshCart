CREATE TABLE dbo.ReviewReports
(
    TenantId UNIQUEIDENTIFIER NULL,
    Id             UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_ReviewReports_Id DEFAULT (NEWSEQUENTIALID()),
    InternalId     BIGINT IDENTITY(1,1) NOT NULL,
    ReviewId       UNIQUEIDENTIFIER NOT NULL,
    ReporterUserId UNIQUEIDENTIFIER NOT NULL,
    Reason         NVARCHAR(500) NOT NULL,
    Status         TINYINT NOT NULL CONSTRAINT DF_ReviewReports_Status DEFAULT (0),
    Resolution     NVARCHAR(1000) NULL,
    ReviewedBy     UNIQUEIDENTIFIER NULL,
    ReviewedOn     DATETIME2(7) NULL,
    CreatedBy      UNIQUEIDENTIFIER NULL,
    CreatedOn      DATETIME2(7) NOT NULL CONSTRAINT DF_ReviewReports_CreatedOn DEFAULT (SYSUTCDATETIME()),
    CreatedDate    DATE NOT NULL CONSTRAINT DF_ReviewReports_CreatedDate DEFAULT (CONVERT(DATE, SYSUTCDATETIME())),
    UpdatedBy      UNIQUEIDENTIFIER NULL,
    UpdatedOn      DATETIME2(7) NULL,
    IsDeleted      BIT NOT NULL CONSTRAINT DF_ReviewReports_IsDeleted DEFAULT (0),
    DeletedBy      UNIQUEIDENTIFIER NULL,
    DeletedAt      DATETIME2(7) NULL,
    CONSTRAINT CK_ReviewReports_Status CHECK (Status BETWEEN 0 AND 2),
    CONSTRAINT PK_ReviewReports PRIMARY KEY NONCLUSTERED (Id),
    CONSTRAINT FK_ReviewReports_Tenants_TenantId FOREIGN KEY (TenantId) REFERENCES dbo.Tenants(Id),
    CONSTRAINT UQ_ReviewReports_InternalId UNIQUE CLUSTERED (InternalId),
    CONSTRAINT FK_ReviewReports_Reviews_ReviewId FOREIGN KEY (ReviewId) REFERENCES dbo.Reviews(Id),
    CONSTRAINT FK_ReviewReports_AspNetUsers_ReporterUserId FOREIGN KEY (ReporterUserId) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_ReviewReports_AspNetUsers_ReviewedBy FOREIGN KEY (ReviewedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_ReviewReports_AspNetUsers_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_ReviewReports_AspNetUsers_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_ReviewReports_AspNetUsers_DeletedBy FOREIGN KEY (DeletedBy) REFERENCES dbo.AspNetUsers(Id)
);
GO

CREATE UNIQUE INDEX UX_ReviewReports_Review_Reporter_Active
    ON dbo.ReviewReports(ReviewId, ReporterUserId)
    WHERE IsDeleted = 0;

GO
CREATE INDEX IX_ReviewReports_Status_CreatedOn
    ON dbo.ReviewReports(Status, CreatedOn DESC)
    WHERE IsDeleted = 0;
