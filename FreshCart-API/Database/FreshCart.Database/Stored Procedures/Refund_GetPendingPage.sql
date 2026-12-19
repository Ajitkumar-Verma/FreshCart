CREATE PROCEDURE dbo.Refund_GetPendingPage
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
    DECLARE @Pending TINYINT = 0;

    WITH Matched
    AS (SELECT refund.Id,
               refund.InternalId,
               refund.PaymentId,
               payment.OrderId,
               purchase.OrderNumber,
               refund.Amount,
               refund.Reason,
               refund.SourceKind,
               refund.Status,
               refund.GatewayReference,
               refund.CreatedOn
        FROM   dbo.Refunds AS refund
               INNER JOIN
               dbo.Payments AS payment
               ON payment.Id = refund.PaymentId
               LEFT OUTER JOIN
               dbo.Orders AS purchase
               ON purchase.Id = payment.OrderId
        WHERE  refund.Status = @Pending
               AND refund.IsDeleted = @IsDeleted
               AND payment.IsDeleted = @IsDeleted
               AND (@Query = N''
                    OR CHARINDEX(@Query, purchase.OrderNumber) > 0
                    OR CHARINDEX(@Query, refund.Reason) > 0))
    SELECT   Id,
             PaymentId,
             OrderId,
             OrderNumber,
             Amount,
             Reason,
             SourceKind,
             Status,
             GatewayReference,
             CreatedOn,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'order' THEN OrderNumber WHEN N'reason' THEN Reason END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'order' THEN OrderNumber WHEN N'reason' THEN Reason END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'amount' THEN Amount END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'amount' THEN Amount END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END DESC,
             InternalId ASC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
