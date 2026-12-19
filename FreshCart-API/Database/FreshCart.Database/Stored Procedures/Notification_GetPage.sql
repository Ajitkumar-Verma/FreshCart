CREATE PROCEDURE dbo.Notification_GetPage
(
    @UserId UNIQUEIDENTIFIER,
    @Query NVARCHAR (160),
    @UnreadOnly BIT = 0,
    @Kind NVARCHAR (20) = NULL,
    @Since DATETIME2 (7) = NULL,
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
    DECLARE @OrderKind NVARCHAR (20) = N'order';
    DECLARE @ProductKind NVARCHAR (20) = N'product';

    WITH Matched
    AS (SELECT Id,
               InternalId,
               Title,
               Message,
               ReadAt,
               CreatedOn,
               ProductId
        FROM   dbo.Notifications
        WHERE  UserId = @UserId
               AND IsDeleted = @IsDeleted
               AND (@Query = N''
                    OR CHARINDEX(@Query, Title) > 0
                    OR CHARINDEX(@Query, Message) > 0)
               AND (@UnreadOnly = 0
                    OR ReadAt IS NULL)
               AND (@Kind IS NULL
                    OR (@Kind = @ProductKind
                        AND ProductId IS NOT NULL)
                    OR (@Kind = @OrderKind
                        AND ProductId IS NULL))
               AND (@Since IS NULL
                    OR CreatedOn >= @Since))
    SELECT   Id,
             Title,
             Message,
             ReadAt,
             CreatedOn,
             ProductId,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'title' THEN Title END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'title' THEN Title END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
