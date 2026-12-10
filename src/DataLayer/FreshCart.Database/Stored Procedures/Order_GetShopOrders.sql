CREATE PROCEDURE dbo.Order_GetShopOrders
    @ShopId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT shopOrder.Id,
           shopOrder.OrderId,
           shopOrder.ShopId,
           shopOrder.ShopBranchId,
           shopOrder.DeliveryDate,
           shopOrder.Status,
           shopOrder.DeliveryFee,
           shopOrder.DeliveryInstructions,
           customerOrder.OrderNumber,
           shopOrder.DeliveryFee + ISNULL(
               (
                   SELECT SUM(item.LineTotal)
                   FROM dbo.OrderItems AS item
                   WHERE item.ShopOrderId = shopOrder.Id
                     AND item.IsDeleted = 0
               ),
               0
           ) AS ShopOrderTotal,
           shopOrder.CreatedOn
    FROM dbo.ShopOrders AS shopOrder
    INNER JOIN dbo.Orders AS customerOrder ON customerOrder.Id = shopOrder.OrderId
    WHERE shopOrder.ShopId = @ShopId
      AND shopOrder.IsDeleted = 0
      AND customerOrder.IsDeleted = 0
    ORDER BY shopOrder.CreatedOn DESC;
END;
