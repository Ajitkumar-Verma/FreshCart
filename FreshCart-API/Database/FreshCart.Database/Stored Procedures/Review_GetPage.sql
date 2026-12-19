CREATE PROCEDURE dbo.Review_GetPage
(
    @ProductId UNIQUEIDENTIFIER,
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
    DECLARE @Published BIT = 1;
    DECLARE @Ascending BIT = 0;
    DECLARE @Descending BIT = 1;

    WITH Matched
    AS (SELECT review.Id,
               review.InternalId,
               review.ProductId,
               review.UserId,
               review.OrderItemId,
               review.Rating,
               review.Comment,
               review.IsPublished,
               review.CreatedOn
        FROM   dbo.Reviews AS review
        WHERE  review.ProductId = @ProductId
               AND review.IsPublished = @Published
               AND review.IsDeleted = @IsDeleted
               AND (@Query = N''
                    OR CHARINDEX(@Query, review.Comment) > 0))
    SELECT   Id,
             ProductId,
             UserId,
             OrderItemId,
             Rating,
             Comment,
             IsPublished,
             CreatedOn,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'rating' THEN Rating END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'rating' THEN Rating END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
