CREATE PROCEDURE dbo.Order_Search
(
    @Query NVARCHAR (160),
    @Take INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   TOP (@Take) purchase.Id,
                         purchase.OrderNumber,
                         purchase.OrderStatus,
                         purchase.PaymentStatus,
                         purchase.Subtotal,
                         purchase.DeliveryFee,
                         purchase.DiscountAmount,
                         purchase.GrandTotal,
                         purchase.CurrencyCode,
                         purchase.CreatedOn,
                         TRY_CONVERT (DECIMAL (12, 2), JSON_VALUE(document.SnapshotJson, '$.Tax.TaxAmount')) AS IncludedGstAmount,
                         purchaser.CustomerName,
                         purchaser.CustomerEmail,
                         COALESCE (items.ProductName, N'') AS ProductName,
                         items.ItemCount
    FROM     dbo.Orders AS purchase
             INNER JOIN
             dbo.Users AS account
             ON account.Id = purchase.UserId
             LEFT OUTER JOIN
             dbo.OrderDocumentCurrent AS document
             ON document.OrderId = purchase.Id
                AND document.IsDeleted = @IsDeleted CROSS APPLY (SELECT COALESCE (NULLIF (JSON_VALUE(document.SnapshotJson, '$.CustomerName'), N''), NULLIF (account.DisplayName, N''), account.Email, N'') AS CustomerName,
                                                               COALESCE (NULLIF (JSON_VALUE(document.SnapshotJson, '$.CustomerEmail'), N''), account.Email, N'') AS CustomerEmail) AS purchaser OUTER APPLY (SELECT MIN(item.ProductName) AS ProductName,
                                                                                                                                                                                                                    COUNT(*) AS ItemCount
                                                                                                                                                                                                             FROM   dbo.ShopOrders AS shipment
                                                                                                                                                                                                                    INNER JOIN
                                                                                                                                                                                                                    dbo.OrderItems AS item
                                                                                                                                                                                                                    ON item.ShopOrderId = shipment.Id
                                                                                                                                                                                                                       AND item.IsDeleted = @IsDeleted
                                                                                                                                                                                                             WHERE  shipment.OrderId = purchase.Id
                                                                                                                                                                                                                    AND shipment.IsDeleted = @IsDeleted) AS items
    WHERE    purchase.IsDeleted = @IsDeleted
             AND (@Query = N''
                  OR purchase.Id = TRY_CONVERT (UNIQUEIDENTIFIER, @Query)
                  OR CHARINDEX(@Query, purchase.OrderNumber) > 0
                  OR CHARINDEX(@Query, purchaser.CustomerName) > 0
                  OR CHARINDEX(@Query, purchaser.CustomerEmail) > 0
                  OR EXISTS (SELECT 1
                             FROM   dbo.ShopOrders AS shipment
                                    INNER JOIN
                                    dbo.OrderItems AS item
                                    ON item.ShopOrderId = shipment.Id
                                       AND item.IsDeleted = @IsDeleted
                             WHERE  shipment.OrderId = purchase.Id
                                    AND shipment.IsDeleted = @IsDeleted
                                    AND CHARINDEX(@Query, item.ProductName) > 0))
    ORDER BY purchase.CreatedOn DESC, purchase.InternalId DESC;
END
