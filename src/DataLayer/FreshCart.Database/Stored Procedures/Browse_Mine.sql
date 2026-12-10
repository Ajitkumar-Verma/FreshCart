CREATE PROCEDURE dbo.Browse_Mine
(
    @UserId UNIQUEIDENTIFIER,
    @Query NVARCHAR (160),
    @Take INT,
    @Skip INT,
    @Status TINYINT=NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   purchase.Id,
             purchase.OrderNumber,
             purchase.OrderStatus,
             purchase.PaymentStatus,
             purchase.Subtotal,
             purchase.DeliveryFee,
             purchase.DiscountAmount,
             purchase.GrandTotal,
             purchase.CurrencyCode,
             purchase.CreatedOn,
             (SELECT   TOP (1) payment.Method
              FROM     dbo.Payments AS payment
              WHERE    payment.OrderId = purchase.Id
                       AND payment.IsDeleted = @IsDeleted
              ORDER BY payment.InternalId DESC) AS PaymentMethod,
             TRY_CONVERT (DECIMAL (12, 2), JSON_VALUE(document.SnapshotJson, '$.Tax.TaxAmount')) AS IncludedGstAmount
    FROM     dbo.Orders AS purchase
             LEFT OUTER JOIN
             dbo.OrderDocumentCurrent AS document
             ON document.OrderId = purchase.Id
                AND document.IsDeleted = @IsDeleted
    WHERE    purchase.UserId = @UserId
             AND purchase.IsDeleted = @IsDeleted
             AND (@Status IS NULL
                  OR purchase.OrderStatus = @Status)
             AND (@Query = N''
                  OR CHARINDEX(@Query, purchase.OrderNumber) > 0
                  OR EXISTS (SELECT 1
                             FROM   dbo.ShopOrders AS shipment
                                    INNER JOIN
                                    dbo.OrderItems AS item
                                    ON item.ShopOrderId = shipment.Id
                                       AND item.IsDeleted = @IsDeleted
                             WHERE  shipment.OrderId = purchase.Id
                                    AND shipment.IsDeleted = @IsDeleted
                                    AND CHARINDEX(@Query, item.ProductName) > 0))
    ORDER BY purchase.CreatedOn DESC, purchase.InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
