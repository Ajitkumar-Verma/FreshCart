CREATE PROCEDURE dbo.OrderDispute_GetPendingPage
(
    @Query NVARCHAR (160),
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
    AS (SELECT dispute.Id,
               dispute.InternalId,
               dispute.OrderId,
               purchase.OrderNumber,
               dispute.RaisedByUserId,
               dispute.Reason,
               dispute.Status,
               dispute.Resolution,
               dispute.CreatedOn,
               dispute.ResolvedOn
        FROM   dbo.OrderDisputes AS dispute
               LEFT OUTER JOIN
               dbo.Orders AS purchase
               ON purchase.Id = dispute.OrderId
        WHERE  dispute.IsDeleted = @IsDeleted
               AND dispute.Status IN (0, 1)
               AND (@Query = N''
                    OR CHARINDEX(@Query, purchase.OrderNumber) > 0
                    OR CHARINDEX(@Query, dispute.Reason) > 0))
    SELECT   Id,
             OrderId,
             OrderNumber,
             RaisedByUserId,
             Reason,
             Status,
             Resolution,
             CreatedOn,
             ResolvedOn,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'order' THEN OrderNumber WHEN N'reason' THEN Reason END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'order' THEN OrderNumber WHEN N'reason' THEN Reason END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'status' THEN Status END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'status' THEN Status END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END DESC,
             InternalId ASC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
