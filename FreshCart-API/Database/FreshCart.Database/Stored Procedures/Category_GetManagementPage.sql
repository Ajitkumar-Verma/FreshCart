CREATE PROCEDURE dbo.Category_GetManagementPage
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

    DECLARE @Ascending BIT = 0;
    DECLARE @Descending BIT = 1;

    WITH Matched
    AS (SELECT category.Id,
               category.InternalId,
               category.ParentCategoryId,
               category.Name,
               category.Slug,
               category.IsActive,
               category.SortOrder,
               category.IsDeleted,
               CASE WHEN category.IsDeleted = 1 THEN 2 WHEN category.IsActive = 0 THEN 1 ELSE 0 END AS StatusRank
        FROM   dbo.Categories AS category
        WHERE  @Query = N''
               OR CHARINDEX(@Query, category.Name) > 0
               OR CHARINDEX(@Query, category.Slug) > 0)
    SELECT   Id,
             ParentCategoryId,
             Name,
             Slug,
             IsActive,
             SortOrder,
             IsDeleted,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'name' THEN Name WHEN N'slug' THEN Slug END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'name' THEN Name WHEN N'slug' THEN Slug END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'order' THEN SortOrder WHEN N'status' THEN StatusRank END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'order' THEN SortOrder WHEN N'status' THEN StatusRank END END DESC,
             Name,
             InternalId
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
