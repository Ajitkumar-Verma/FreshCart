CREATE PROCEDURE dbo.Support_ByOrder
(
    @OrderId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   support.Id,
             support.OrderId,
             support.ShopOrderId,
             shipment.ShopId,
             purchase.UserId AS CustomerUserId,
             purchase.OrderNumber,
             shop.Name AS ShopName,
             support.Subject,
             support.OrderItemId,
             support.IssueType,
             support.AffectedQuantity,
             support.ProductName,
             support.UnitName,
             support.Resolution,
             support.ResolutionNote,
             support.ResolvedOn,
             support.Status,
             support.CreatedOn,
             support.UpdatedOn
    FROM     dbo.SupportCases AS support WITH (UPDLOCK, HOLDLOCK)
             INNER JOIN
             dbo.Orders AS purchase
             ON purchase.Id = support.OrderId
                AND purchase.IsDeleted = @IsDeleted
             LEFT OUTER JOIN
             dbo.ShopOrders AS shipment
             ON shipment.Id = support.ShopOrderId
                AND shipment.IsDeleted = @IsDeleted
             LEFT OUTER JOIN
             dbo.Shops AS shop
             ON shop.Id = shipment.ShopId
    WHERE    support.OrderId = @OrderId
             AND support.IsDeleted = @IsDeleted
    ORDER BY support.CreatedOn DESC, support.InternalId DESC;
END
