CREATE PROCEDURE dbo.Shop_GetById
(
    @ShopId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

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
