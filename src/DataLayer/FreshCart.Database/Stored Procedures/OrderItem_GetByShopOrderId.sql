CREATE PROCEDURE dbo.OrderItem_GetByShopOrderId
    @ShopOrderId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id,
           ProductVariantId,
           ProductName,
           UnitName,
           Quantity,
           UnitPrice,
           LineTotal
    FROM dbo.OrderItems
    WHERE ShopOrderId = @ShopOrderId
      AND IsDeleted = 0
    ORDER BY CreatedOn;
END;
