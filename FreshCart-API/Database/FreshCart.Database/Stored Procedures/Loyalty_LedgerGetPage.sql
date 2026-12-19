CREATE PROCEDURE dbo.Loyalty_LedgerGetPage
(
    @UserId UNIQUEIDENTIFIER,
    @Query NVARCHAR (160),
    @EntryType NVARCHAR (20) = NULL,
    @Skip INT,
    @Take INT,
    @SortBy NVARCHAR (40),
    @SortDescending BIT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Ascending BIT = 0;
    DECLARE @Descending BIT = 1;
    DECLARE @EarnedType NVARCHAR (20) = N'earned';
    DECLARE @UsedType NVARCHAR (20) = N'used';

    WITH Matched
    AS (SELECT entry.Id,
               entry.InternalId,
               entry.OrderId,
               entry.OrderNumber,
               entry.Kind,
               entry.Points,
               entry.NoteCode,
               entry.CreatedOn
        FROM   dbo.LoyaltyLedger AS entry
        WHERE  entry.UserId = @UserId
               AND (@Query = N''
                    OR CHARINDEX(@Query, entry.OrderNumber) > 0)
               AND (@EntryType IS NULL
                    OR (@EntryType = @EarnedType
                        AND entry.Points > 0)
                    OR (@EntryType = @UsedType
                        AND entry.Points < 0)))
    SELECT   Id,
             OrderId,
             OrderNumber,
             Kind,
             Points,
             NoteCode,
             CreatedOn,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'order' THEN OrderNumber END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'order' THEN OrderNumber END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'points' THEN Points END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'points' THEN Points END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
