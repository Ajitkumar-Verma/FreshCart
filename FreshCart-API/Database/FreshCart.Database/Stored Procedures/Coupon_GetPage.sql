CREATE PROCEDURE dbo.Coupon_GetPage
(
    @ManagedByUserId UNIQUEIDENTIFIER = NULL,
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
    AS (SELECT coupon.Id,
               coupon.InternalId,
               coupon.ShopId,
               coupon.Code,
               coupon.DiscountType,
               coupon.DiscountValue,
               coupon.MinimumOrder,
               coupon.StartsAt,
               coupon.EndsAt,
               coupon.UsageLimit,
               coupon.IsActive,
               coupon.CreatedOn
        FROM   dbo.Coupons AS coupon
        WHERE  coupon.IsDeleted = @IsDeleted
               AND (@Query = N''
                    OR CHARINDEX(@Query, coupon.Code) > 0)
               AND (@IsActive IS NULL
                    OR coupon.IsActive = @IsActive)
               AND (@ManagedByUserId IS NULL
                    OR (coupon.ShopId IS NOT NULL
                        AND EXISTS (SELECT 1
                                    FROM   dbo.Shops AS shop
                                    WHERE  shop.Id = coupon.ShopId
                                           AND shop.IsDeleted = @IsDeleted
                                           AND (shop.OwnerUserId = @ManagedByUserId
                                                OR EXISTS (SELECT 1
                                                           FROM   dbo.ShopMemberships AS membership
                                                           WHERE  membership.ShopId = shop.Id
                                                                  AND membership.UserId = @ManagedByUserId
                                                                  AND membership.IsActive = 1
                                                                  AND membership.IsDeleted = @IsDeleted)
                                                OR EXISTS (SELECT 1
                                                           FROM   dbo.UserRoles AS userRole
                                                                  INNER JOIN
                                                                  dbo.Roles AS role
                                                                  ON role.Id = userRole.RoleId
                                                           WHERE  userRole.UserId = @ManagedByUserId
                                                                  AND userRole.IsDeleted = @IsDeleted
                                                                  AND role.NormalizedName = N'PLATFORMADMIN'
                                                                  AND role.IsDeleted = @IsDeleted))))))
    SELECT   Id,
             ShopId,
             Code,
             DiscountType,
             DiscountValue,
             MinimumOrder,
             StartsAt,
             EndsAt,
             UsageLimit,
             IsActive,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'code' THEN Code END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'code' THEN Code END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'discount' THEN DiscountValue WHEN N'minimumOrder' THEN MinimumOrder END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'discount' THEN DiscountValue WHEN N'minimumOrder' THEN MinimumOrder END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'endsAt' THEN EndsAt WHEN N'createdOn' THEN CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'endsAt' THEN EndsAt WHEN N'createdOn' THEN CreatedOn END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'isActive' THEN IsActive END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'isActive' THEN IsActive END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
