CREATE TABLE dbo.ProductAlerts
(
 Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_ProductAlerts PRIMARY KEY,
 UserId UNIQUEIDENTIFIER NOT NULL CONSTRAINT FK_ProductAlerts_User REFERENCES dbo.AspNetUsers(Id),
 ProductVariantId UNIQUEIDENTIFIER NOT NULL CONSTRAINT FK_ProductAlerts_Variant REFERENCES dbo.ProductVariants(Id),
 StockAlert BIT NOT NULL,
 PriceAlert BIT NOT NULL,
 TargetPrice DECIMAL(10,2) NULL CHECK(TargetPrice>=0),
 LastPrice DECIMAL(10,2) NOT NULL,
 LastCurrencyCode NVARCHAR(3) NOT NULL,
 LastAvailable BIT NOT NULL,
 LastNotifiedOn DATETIME2(7) NULL,
 NextCheckOn DATETIME2(7) NOT NULL DEFAULT SYSUTCDATETIME(),
 CreatedOn DATETIME2(7) NOT NULL DEFAULT SYSUTCDATETIME(),
 UpdatedOn DATETIME2(7) NOT NULL DEFAULT SYSUTCDATETIME(),
 CONSTRAINT UQ_ProductAlerts_UserVariant UNIQUE(UserId,ProductVariantId),
 CHECK(StockAlert=1 OR PriceAlert=1),
 CHECK(PriceAlert=1 OR TargetPrice IS NULL)
);
GO
CREATE INDEX IX_ProductAlerts_Due ON dbo.ProductAlerts(NextCheckOn,Id);
