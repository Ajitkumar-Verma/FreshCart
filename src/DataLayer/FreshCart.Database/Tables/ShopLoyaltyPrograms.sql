CREATE TABLE dbo.ShopLoyaltyPrograms
(
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_ShopLoyaltyPrograms_Id DEFAULT NEWSEQUENTIALID(),
    InternalId BIGINT IDENTITY(1,1) NOT NULL,
    ShopId UNIQUEIDENTIFIER NOT NULL,
    Enabled BIT NOT NULL CONSTRAINT DF_ShopLoyaltyPrograms_Enabled DEFAULT (0),
    CreatedBy UNIQUEIDENTIFIER NULL,
    CreatedOn DATETIME2(7) NOT NULL CONSTRAINT DF_ShopLoyaltyPrograms_CreatedOn DEFAULT SYSUTCDATETIME(),
    CreatedDate DATE NOT NULL CONSTRAINT DF_ShopLoyaltyPrograms_CreatedDate DEFAULT CONVERT(DATE,SYSUTCDATETIME()),
    UpdatedBy UNIQUEIDENTIFIER NULL,
    UpdatedOn DATETIME2(7) NULL,
    IsDeleted BIT NOT NULL CONSTRAINT DF_ShopLoyaltyPrograms_IsDeleted DEFAULT (0),
    DeletedBy UNIQUEIDENTIFIER NULL,
    DeletedAt DATETIME2(7) NULL,
    CONSTRAINT PK_ShopLoyaltyPrograms PRIMARY KEY NONCLUSTERED(Id),
    CONSTRAINT UQ_ShopLoyaltyPrograms_InternalId UNIQUE CLUSTERED(InternalId),
    CONSTRAINT FK_ShopLoyaltyPrograms_CreatedBy FOREIGN KEY(CreatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_ShopLoyaltyPrograms_UpdatedBy FOREIGN KEY(UpdatedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT FK_ShopLoyaltyPrograms_DeletedBy FOREIGN KEY(DeletedBy) REFERENCES dbo.AspNetUsers(Id),
    CONSTRAINT UQ_ShopLoyaltyPrograms_Shop UNIQUE(ShopId),
    CONSTRAINT FK_ShopLoyaltyPrograms_Shop FOREIGN KEY(ShopId) REFERENCES dbo.Shops(Id)
);
GO

