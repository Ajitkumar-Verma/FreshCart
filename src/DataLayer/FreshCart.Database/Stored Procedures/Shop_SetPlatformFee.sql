CREATE PROCEDURE dbo.Shop_SetPlatformFee
    @ShopId UNIQUEIDENTIFIER,
    @PlatformFeePercent DECIMAL(5,2),
    @UpdatedBy UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Shops
    SET PlatformFeePercent = @PlatformFeePercent,
        UpdatedBy = @UpdatedBy,
        UpdatedOn = SYSUTCDATETIME()
    WHERE Id = @ShopId
      AND IsDeleted = 0;

    SELECT Id, Name, Slug, Description, OwnerUserId, Status, PlatformFeePercent
    FROM dbo.Shops
    WHERE Id = @ShopId
      AND IsDeleted = 0;
END;
