CREATE PROCEDURE dbo.OrderEmail_GetPage
(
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
    AS (SELECT email.Id,
               email.InternalId,
               email.OrderId,
               email.UserId,
               email.Recipient,
               email.Title,
               email.Message,
               email.Status,
               email.Attempts,
               email.ManualRetryCount,
               retryActor.DisplayName AS LastManualRetryByDisplayName,
               email.LastManualRetryOn,
               email.CreatedOn,
               email.SentAt
        FROM   dbo.OrderEmails AS email
               LEFT OUTER JOIN
               dbo.Users AS retryActor
               ON retryActor.Id = email.LastManualRetryBy
        WHERE  email.IsDeleted = @IsDeleted
               AND (@Status IS NULL
                    OR email.Status = @Status)
               AND (@Query = N''
                    OR CHARINDEX(@Query, email.Recipient) > 0
                    OR CHARINDEX(@Query, email.Title) > 0))
    SELECT   Id,
             OrderId,
             UserId,
             Recipient,
             Title,
             Message,
             Status,
             Attempts,
             ManualRetryCount,
             LastManualRetryByDisplayName,
             LastManualRetryOn,
             CreatedOn,
             SentAt,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'subject' THEN Title WHEN N'recipient' THEN Recipient END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'subject' THEN Title WHEN N'recipient' THEN Recipient END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'status' THEN Status WHEN N'attempts' THEN Attempts END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'status' THEN Status WHEN N'attempts' THEN Attempts END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
