CREATE PROCEDURE dbo.ReviewReport_GetPendingPage
(
    @Query NVARCHAR (160),
    @PendingStatus TINYINT,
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
    AS (SELECT report.Id,
               report.InternalId,
               report.ReviewId,
               report.ReporterUserId,
               report.Reason,
               report.Status,
               report.Resolution,
               report.CreatedOn,
               report.ReviewedOn
        FROM   dbo.ReviewReports AS report
        WHERE  report.IsDeleted = @IsDeleted
               AND report.Status = @PendingStatus
               AND (@Query = N''
                    OR CHARINDEX(@Query, report.Reason) > 0))
    SELECT   Id,
             ReviewId,
             ReporterUserId,
             Reason,
             Status,
             Resolution,
             CreatedOn,
             ReviewedOn,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'reason' THEN Reason END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'reason' THEN Reason END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END DESC,
             InternalId
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
