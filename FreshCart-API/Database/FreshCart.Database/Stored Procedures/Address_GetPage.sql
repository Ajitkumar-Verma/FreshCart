CREATE PROCEDURE dbo.Address_GetPage
(
    @UserId UNIQUEIDENTIFIER,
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

    WITH Matched
    AS (SELECT Id,
               InternalId,
               [Label],
               RecipientName,
               Phone,
               AddressLine,
               City,
               PostalCode,
               StateCode,
               DeliveryInstructions,
               IsDefault,
               CAST (IsDefault AS INT) AS DefaultRank,
               CreatedOn
        FROM   dbo.Addresses
        WHERE  UserId = @UserId
               AND IsDeleted = @IsDeleted
               AND (@Query = N''
                    OR CHARINDEX(@Query, [Label]) > 0
                    OR CHARINDEX(@Query, RecipientName) > 0
                    OR CHARINDEX(@Query, AddressLine) > 0
                    OR CHARINDEX(@Query, City) > 0
                    OR CHARINDEX(@Query, PostalCode) > 0
                    OR CHARINDEX(@Query, Phone) > 0))
    SELECT   Id,
             [Label],
             RecipientName,
             Phone,
             AddressLine,
             City,
             PostalCode,
             StateCode,
             DeliveryInstructions,
             IsDefault,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'label' THEN [Label] WHEN N'recipient' THEN RecipientName WHEN N'city' THEN City WHEN N'postalCode' THEN PostalCode END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'label' THEN [Label] WHEN N'recipient' THEN RecipientName WHEN N'city' THEN City WHEN N'postalCode' THEN PostalCode END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'default' THEN DefaultRank END END DESC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'default' THEN DefaultRank END END ASC,
             CASE WHEN @SortDescending = @Ascending THEN CreatedOn END DESC,
             CASE WHEN @SortDescending = @Descending THEN CreatedOn END ASC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
