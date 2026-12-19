CREATE PROCEDURE dbo.Browse_Mine
(
    @UserId UNIQUEIDENTIFIER,
    @Query NVARCHAR (160),
    @Take INT,
    @Skip INT,
    @Status TINYINT = NULL,
    @From DATE = NULL,
    @To DATE = NULL,
    @SortBy NVARCHAR (40),
    @SortDescending BIT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;
    DECLARE @Ascending BIT = 0;
    DECLARE @Descending BIT = 1;

    WITH Matched
    AS (SELECT purchase.Id,
               purchase.InternalId,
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
        FROM   dbo.Orders AS purchase
               LEFT OUTER JOIN
               dbo.OrderDocumentCurrent AS document
               ON document.OrderId = purchase.Id
                  AND document.IsDeleted = @IsDeleted
        WHERE  purchase.UserId = @UserId
               AND purchase.IsDeleted = @IsDeleted
               AND (@Status IS NULL
                    OR purchase.OrderStatus = @Status)
               AND (@From IS NULL
                    OR purchase.CreatedOn >= @From)
               AND (@To IS NULL
                    OR purchase.CreatedOn < DATEADD(DAY, 1, @To))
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
                                      AND CHARINDEX(@Query, item.ProductName) > 0)))
    SELECT   Id,
             OrderNumber,
             OrderStatus,
             PaymentStatus,
             Subtotal,
             DeliveryFee,
             DiscountAmount,
             GrandTotal,
             CurrencyCode,
             CreatedOn,
             PaymentMethod,
             IncludedGstAmount,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'number' THEN OrderNumber END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'number' THEN OrderNumber END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'status' THEN OrderStatus WHEN N'payment' THEN PaymentStatus WHEN N'total' THEN GrandTotal END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'status' THEN OrderStatus WHEN N'payment' THEN PaymentStatus WHEN N'total' THEN GrandTotal END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
