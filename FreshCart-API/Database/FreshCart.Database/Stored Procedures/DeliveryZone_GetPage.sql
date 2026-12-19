CREATE PROCEDURE dbo.DeliveryZone_GetPage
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

    WITH Matched
    AS (SELECT zone.Id,
               zone.InternalId,
               zone.ShopBranchId,
               zone.Name,
               zone.PostalCode,
               zone.DeliveryFee,
               zone.MinimumOrder,
               zone.IsActive
        FROM   dbo.DeliveryZones AS zone
        WHERE  zone.ShopBranchId = @ShopBranchId
               AND zone.IsDeleted = @IsDeleted
               AND (@Query = N''
                    OR CHARINDEX(@Query, zone.Name) > 0
                    OR CHARINDEX(@Query, zone.PostalCode) > 0)
               AND (@IsActive IS NULL
                    OR zone.IsActive = @IsActive))
    SELECT   Id,
             ShopBranchId,
             Name,
             PostalCode,
             DeliveryFee,
             MinimumOrder,
             IsActive,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'name' THEN Name WHEN N'postalCode' THEN PostalCode END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'name' THEN Name WHEN N'postalCode' THEN PostalCode END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'deliveryFee' THEN DeliveryFee WHEN N'minimumOrder' THEN MinimumOrder END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'deliveryFee' THEN DeliveryFee WHEN N'minimumOrder' THEN MinimumOrder END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'isActive' THEN IsActive END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'isActive' THEN IsActive END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
