CREATE PROCEDURE dbo.Shop_GetApprovedPage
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
    DECLARE @ApprovedStatus TINYINT = 1;

    WITH Matched
    AS (SELECT Id,
               InternalId,
               Name,
               Slug,
               Description,
               OwnerUserId,
               Status,
               PlatformFeePercent,
               CreatedOn
        FROM   dbo.Shops
        WHERE  Status = @ApprovedStatus
               AND IsDeleted = @IsDeleted
               AND (@Query = N''
                    OR CHARINDEX(@Query, Name) > 0
                    OR CHARINDEX(@Query, Description) > 0))
    SELECT   Id,
             Name,
             Slug,
             Description,
             OwnerUserId,
             Status,
             PlatformFeePercent,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'name' THEN Name END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'name' THEN Name END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END DESC,
             InternalId ASC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
