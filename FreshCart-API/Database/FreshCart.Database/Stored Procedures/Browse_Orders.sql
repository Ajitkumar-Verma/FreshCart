CREATE PROCEDURE dbo.Browse_Orders
(
    @Query NVARCHAR (160),
    @Take INT,
    @Skip INT,
    @Status TINYINT = NULL,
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
               TRY_CONVERT (DECIMAL (12, 2), JSON_VALUE(document.SnapshotJson, '$.Tax.TaxAmount')) AS IncludedGstAmount,
               purchaser.CustomerName,
               purchaser.CustomerEmail,
               COALESCE (items.ProductName, N'') AS ProductName,
               items.ItemCount
        FROM   dbo.Orders AS purchase
               INNER JOIN
               dbo.Users AS account
               ON account.Id = purchase.UserId
               LEFT OUTER JOIN
               dbo.OrderDocumentCurrent AS document
               ON document.OrderId = purchase.Id
                  AND document.IsDeleted = @IsDeleted
               CROSS APPLY (SELECT COALESCE (NULLIF (JSON_VALUE(document.SnapshotJson, '$.CustomerName'), N''), NULLIF (account.DisplayName, N''), account.Email, N'') AS CustomerName,
                                   COALESCE (NULLIF (JSON_VALUE(document.SnapshotJson, '$.CustomerEmail'), N''), account.Email, N'') AS CustomerEmail) AS purchaser
               OUTER APPLY (SELECT MIN(item.ProductName) AS ProductName,
                                   COUNT(*) AS ItemCount
                            FROM   dbo.ShopOrders AS shipment
                                   INNER JOIN
                                   dbo.OrderItems AS item
                                   ON item.ShopOrderId = shipment.Id
                                      AND item.IsDeleted = @IsDeleted
                            WHERE  shipment.OrderId = purchase.Id
                                   AND shipment.IsDeleted = @IsDeleted) AS items
        WHERE  purchase.IsDeleted = @IsDeleted
               AND (@Status IS NULL
                    OR purchase.OrderStatus = @Status)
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
             IncludedGstAmount,
             CustomerName,
             CustomerEmail,
             ProductName,
             ItemCount,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'number' THEN OrderNumber WHEN N'customer' THEN CustomerName END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'number' THEN OrderNumber WHEN N'customer' THEN CustomerName END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'status' THEN OrderStatus WHEN N'payment' THEN PaymentStatus WHEN N'total' THEN GrandTotal END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'status' THEN OrderStatus WHEN N'payment' THEN PaymentStatus WHEN N'total' THEN GrandTotal END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY
    -- The administrator search combines optional text and status predicates over JSON columns, so one cached plan can be very slow for another argument set.
    OPTION (RECOMPILE);
END
