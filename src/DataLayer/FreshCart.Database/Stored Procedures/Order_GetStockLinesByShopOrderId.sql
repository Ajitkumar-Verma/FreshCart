CREATE PROCEDURE dbo.Order_GetStockLinesByShopOrderId
    @ShopOrderId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT shopOrder.ShopBranchId,
           COALESCE((SELECT TOP(1) proposal.ProductVariantId FROM dbo.SubstitutionProposals proposal WHERE proposal.OrderItemId=item.Id AND proposal.Status=1),item.ProductVariantId) AS ProductVariantId,
           item.Quantity
    FROM dbo.ShopOrders AS shopOrder
    INNER JOIN dbo.OrderItems AS item ON item.ShopOrderId = shopOrder.Id
    WHERE shopOrder.Id = @ShopOrderId
      AND shopOrder.IsDeleted = 0
      AND item.ProductVariantId IS NOT NULL
      AND item.IsDeleted = 0;
END;
