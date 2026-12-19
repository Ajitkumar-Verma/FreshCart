CREATE PROCEDURE dbo.Return_Items
(
    @OrderId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT item.Id AS OrderItemId,
           variant.ProductId,
           item.ProductVariantId,
           shipment.ShopId,
           shipment.Id AS ShopOrderId,
           shop.Name AS ShopName,
           item.ProductName,
           item.Quantity,
           item.LineTotal,
           shipment.Status,
           CASE WHEN shipment.Status = 5 THEN shipment.UpdatedOn END AS DeliveredAt
    FROM   dbo.OrderItems AS item
           INNER JOIN
           dbo.ShopOrders AS shipment
           ON shipment.Id = item.ShopOrderId
              AND shipment.IsDeleted = @IsDeleted
           INNER JOIN
           dbo.Shops AS shop
           ON shop.Id = shipment.ShopId
           LEFT OUTER JOIN
           dbo.ProductVariants AS variant
           ON variant.Id = item.ProductVariantId
    WHERE  shipment.OrderId = @OrderId
           AND item.IsDeleted = @IsDeleted;
END
