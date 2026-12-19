CREATE PROCEDURE dbo.ShopBranch_GetManagedPage
(
    @ShopId UNIQUEIDENTIFIER,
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
    AS (SELECT branch.Id,
               branch.InternalId,
               branch.ShopId,
               branch.Name,
               branch.AddressLine,
               branch.City,
               branch.PostalCode,
               branch.Latitude,
               branch.Longitude,
               branch.IsActive
        FROM   dbo.ShopBranches AS branch
        WHERE  branch.ShopId = @ShopId
               AND branch.IsDeleted = @IsDeleted
               AND (@Query = N''
                    OR CHARINDEX(@Query, branch.Name) > 0
                    OR CHARINDEX(@Query, branch.City) > 0
                    OR CHARINDEX(@Query, branch.AddressLine) > 0
                    OR CHARINDEX(@Query, branch.PostalCode) > 0)
               AND (@IsActive IS NULL
                    OR branch.IsActive = @IsActive))
    SELECT   Id,
             ShopId,
             Name,
             AddressLine,
             City,
             PostalCode,
             Latitude,
             Longitude,
             IsActive,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'name' THEN Name WHEN N'city' THEN City WHEN N'address' THEN AddressLine WHEN N'postalCode' THEN PostalCode END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'name' THEN Name WHEN N'city' THEN City WHEN N'address' THEN AddressLine WHEN N'postalCode' THEN PostalCode END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'isActive' THEN IsActive END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'isActive' THEN IsActive END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
