CREATE PROCEDURE dbo.Return_ByShop
(
    @ShopId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   request.Id,
             request.OrderId,
             request.ShopOrderId,
             request.OrderItemId,
             shipment.ShopId,
             purchase.OrderNumber,
             purchase.CurrencyCode,
             item.ProductName,
             request.Quantity,
             request.EstimatedRefund,
             request.Reason,
             request.Status,
             request.Note,
             request.RefundId,
             request.CreatedOn
    FROM     dbo.ReturnRequests AS request
             INNER JOIN
             dbo.ShopOrders AS shipment
             ON shipment.Id = request.ShopOrderId
             INNER JOIN
             dbo.Orders AS purchase
             ON purchase.Id = request.OrderId
             INNER JOIN
             dbo.OrderItems AS item
             ON item.Id = request.OrderItemId
    WHERE    shipment.ShopId = @ShopId
             AND request.IsDeleted = @IsDeleted
    ORDER BY request.CreatedOn DESC;
END
