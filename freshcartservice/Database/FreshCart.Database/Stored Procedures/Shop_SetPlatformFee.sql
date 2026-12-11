CREATE PROCEDURE dbo.Shop_SetPlatformFee
(
    @ShopId UNIQUEIDENTIFIER,
    @PlatformFeePercent DECIMAL (5, 2),
    @UpdatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE dbo.Shops
    SET    PlatformFeePercent = @PlatformFeePercent,
           UpdatedBy          = @UpdatedBy,
           UpdatedOn          = SYSUTCDATETIME()
    WHERE  Id = @ShopId
           AND IsDeleted = @IsDeleted;

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
