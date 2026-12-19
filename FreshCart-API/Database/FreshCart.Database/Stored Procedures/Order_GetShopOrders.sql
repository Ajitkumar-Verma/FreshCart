CREATE PROCEDURE dbo.Order_GetShopOrders
(
    @ShopId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   shopOrder.Id,
             shopOrder.OrderId,
             shopOrder.ShopId,
             shopOrder.ShopBranchId,
             shopOrder.DeliveryDate,
             shopOrder.Status,
             shopOrder.DeliveryFee,
             shopOrder.DeliveryInstructions,
             customerOrder.OrderNumber,
             shopOrder.DeliveryFee + ISNULL((SELECT SUM(item.LineTotal)
                                             FROM   dbo.OrderItems AS item
                                             WHERE  item.ShopOrderId = shopOrder.Id
                                                    AND item.IsDeleted = @IsDeleted), 0) AS ShopOrderTotal,
             shopOrder.CreatedOn
    FROM     dbo.ShopOrders AS shopOrder
             INNER JOIN
             dbo.Orders AS customerOrder
             ON customerOrder.Id = shopOrder.OrderId
    WHERE    shopOrder.ShopId = @ShopId
             AND shopOrder.IsDeleted = @IsDeleted
             AND customerOrder.IsDeleted = @IsDeleted
    ORDER BY shopOrder.CreatedOn DESC;
END
