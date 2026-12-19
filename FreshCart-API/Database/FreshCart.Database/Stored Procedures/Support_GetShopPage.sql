CREATE PROCEDURE dbo.Support_GetShopPage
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
    AS (SELECT support.Id,
               support.InternalId,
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
        FROM   dbo.SupportCases AS support
               INNER JOIN
               dbo.Orders AS purchase
               ON purchase.Id = support.OrderId
                  AND purchase.IsDeleted = @IsDeleted
               INNER JOIN
               dbo.ShopOrders AS shipment
               ON shipment.Id = support.ShopOrderId
                  AND shipment.IsDeleted = @IsDeleted
               LEFT OUTER JOIN
               dbo.Shops AS shop
               ON shop.Id = shipment.ShopId
        WHERE  shipment.ShopId = @ShopId
               AND support.IsDeleted = @IsDeleted
               AND (@Status IS NULL
                    OR support.Status = @Status)
               AND (@Query = N''
                    OR CHARINDEX(@Query, support.Subject) > 0
                    OR CHARINDEX(@Query, purchase.OrderNumber) > 0
                    OR CHARINDEX(@Query, support.ProductName) > 0))
    SELECT   Id,
             OrderId,
             ShopOrderId,
             ShopId,
             CustomerUserId,
             OrderNumber,
             ShopName,
             Subject,
             OrderItemId,
             IssueType,
             AffectedQuantity,
             ProductName,
             UnitName,
             Resolution,
             ResolutionNote,
             ResolvedOn,
             Status,
             CreatedOn,
             UpdatedOn,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'subject' THEN Subject WHEN N'order' THEN OrderNumber END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'subject' THEN Subject WHEN N'order' THEN OrderNumber END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'status' THEN Status END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'status' THEN Status END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
