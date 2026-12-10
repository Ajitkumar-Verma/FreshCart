CREATE PROCEDURE dbo.Shop_Update
(
    @Id UNIQUEIDENTIFIER,
    @Name NVARCHAR (160),
    @Slug NVARCHAR (180),
    @Description NVARCHAR (1000)=NULL,
    @UpdatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Shops
    SET    Name        = @Name,
           Slug        = @Slug,
           Description = @Description,
           UpdatedBy   = @UpdatedBy,
           UpdatedOn   = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND IsDeleted = @IsDeleted;
    SELECT Id,
           Name,
           Slug,
           Description,
           OwnerUserId,
           Status,
           PlatformFeePercent
    FROM   dbo.Shops
    WHERE  Id = @Id
           AND IsDeleted = @IsDeleted;
END
