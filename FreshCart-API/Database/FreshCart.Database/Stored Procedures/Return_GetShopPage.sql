CREATE PROCEDURE dbo.Return_GetShopPage
(
    @ShopId UNIQUEIDENTIFIER,
    @Query NVARCHAR (160),
    @Status TINYINT = NULL,
    @Skip INT,
    @Take INT,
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
    AS (SELECT request.Id,
               request.InternalId,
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
        FROM   dbo.ReturnRequests AS request
               INNER JOIN
               dbo.ShopOrders AS shipment
               ON shipment.Id = request.ShopOrderId
               INNER JOIN
               dbo.Orders AS purchase
               ON purchase.Id = request.OrderId
               INNER JOIN
               dbo.OrderItems AS item
               ON item.Id = request.OrderItemId
        WHERE  shipment.ShopId = @ShopId
               AND request.IsDeleted = @IsDeleted
               AND (@Status IS NULL
                    OR request.Status = @Status)
               AND (@Query = N''
                    OR CHARINDEX(@Query, purchase.OrderNumber) > 0
                    OR CHARINDEX(@Query, item.ProductName) > 0
                    OR CHARINDEX(@Query, request.Reason) > 0))
    SELECT   Id,
             OrderId,
             ShopOrderId,
             OrderItemId,
             ShopId,
             OrderNumber,
             CurrencyCode,
             ProductName,
             Quantity,
             EstimatedRefund,
             Reason,
             Status,
             Note,
             RefundId,
             CreatedOn,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'order' THEN OrderNumber WHEN N'product' THEN ProductName END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'order' THEN OrderNumber WHEN N'product' THEN ProductName END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'quantity' THEN Quantity WHEN N'refund' THEN EstimatedRefund WHEN N'status' THEN Status END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'quantity' THEN Quantity WHEN N'refund' THEN EstimatedRefund WHEN N'status' THEN Status END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
