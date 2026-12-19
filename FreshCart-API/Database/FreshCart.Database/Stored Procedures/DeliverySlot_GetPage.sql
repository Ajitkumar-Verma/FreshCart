CREATE PROCEDURE dbo.DeliverySlot_GetPage
(
    @ShopBranchId UNIQUEIDENTIFIER,
    @Query NVARCHAR (160),
    @IsActive BIT = NULL,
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
    DECLARE @ClockStyle INT = 108;
    DECLARE @ClockLength INT = 5;

    WITH Matched
    AS (SELECT slot.Id,
               slot.InternalId,
               slot.ShopBranchId,
               slot.StartsAt,
               slot.EndsAt,
               slot.Capacity,
               slot.IsActive
        FROM   dbo.DeliverySlots AS slot
        WHERE  slot.ShopBranchId = @ShopBranchId
               AND slot.IsDeleted = @IsDeleted
               AND (@Query = N''
                    OR CHARINDEX(@Query, LEFT(CONVERT (NVARCHAR (8), slot.StartsAt, @ClockStyle), @ClockLength)) > 0
                    OR CHARINDEX(@Query, LEFT(CONVERT (NVARCHAR (8), slot.EndsAt, @ClockStyle), @ClockLength)) > 0)
               AND (@IsActive IS NULL
                    OR slot.IsActive = @IsActive))
    SELECT   Id,
             ShopBranchId,
             StartsAt,
             EndsAt,
             Capacity,
             IsActive,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'startsAt' THEN StartsAt WHEN N'endsAt' THEN EndsAt END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'startsAt' THEN StartsAt WHEN N'endsAt' THEN EndsAt END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'capacity' THEN Capacity END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'capacity' THEN Capacity END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'isActive' THEN IsActive END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'isActive' THEN IsActive END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
