CREATE PROCEDURE dbo.Shop_SetPlatformFee
(
    @ShopId UNIQUEIDENTIFIER,
    @PlatformFeePercent DECIMAL (5, 2),
    @UpdatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Shops
    SET    PlatformFeePercent = @PlatformFeePercent,
           UpdatedBy          = @UpdatedBy,
           UpdatedOn          = SYSUTCDATETIME()
    WHERE  Id = @ShopId
           AND IsDeleted = @IsDeleted;
    SELECT Id,
           Name,
           Slug,
           Description,
           OwnerUserId,
           Status,
           PlatformFeePercent
    FROM   dbo.Shops
    WHERE  Id = @ShopId
           AND IsDeleted = @IsDeleted;
END
