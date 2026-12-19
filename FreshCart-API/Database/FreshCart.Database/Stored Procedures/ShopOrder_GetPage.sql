CREATE PROCEDURE dbo.ShopOrder_GetPage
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
    AS (SELECT shopOrder.Id,
               shopOrder.InternalId,
               shopOrder.OrderId,
               shopOrder.ShopId,
               shopOrder.ShopBranchId,
               shopOrder.DeliveryDate,
               shopOrder.Status,
               shopOrder.DeliveryFee,
               shopOrder.DeliveryInstructions,
               customerOrder.OrderNumber,
               branch.Name AS BranchName,
               shopOrder.DeliveryFee + ISNULL((SELECT SUM(item.LineTotal)
                                               FROM   dbo.OrderItems AS item
                                               WHERE  item.ShopOrderId = shopOrder.Id
                                                      AND item.IsDeleted = @IsDeleted), 0) AS ShopOrderTotal,
               shopOrder.CreatedOn
        FROM   dbo.ShopOrders AS shopOrder
               INNER JOIN
               dbo.Orders AS customerOrder
               ON customerOrder.Id = shopOrder.OrderId
               LEFT OUTER JOIN
               dbo.ShopBranches AS branch
               ON branch.Id = shopOrder.ShopBranchId
                  AND branch.IsDeleted = @IsDeleted
        WHERE  shopOrder.ShopId = @ShopId
               AND shopOrder.IsDeleted = @IsDeleted
               AND customerOrder.IsDeleted = @IsDeleted
               AND (@Status IS NULL
                    OR shopOrder.Status = @Status)
               AND (@Query = N''
                    OR CHARINDEX(@Query, customerOrder.OrderNumber) > 0
                    OR CHARINDEX(@Query, branch.Name) > 0))
    SELECT   Id,
             OrderId,
             ShopId,
             ShopBranchId,
             DeliveryDate,
             Status,
             DeliveryFee,
             DeliveryInstructions,
             OrderNumber,
             BranchName,
             ShopOrderTotal,
             CreatedOn,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'order' THEN OrderNumber WHEN N'branch' THEN BranchName END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'order' THEN OrderNumber WHEN N'branch' THEN BranchName END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'status' THEN Status WHEN N'total' THEN ShopOrderTotal END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'status' THEN Status WHEN N'total' THEN ShopOrderTotal END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'delivery' THEN DeliveryDate END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'delivery' THEN DeliveryDate END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
