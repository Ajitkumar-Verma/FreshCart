CREATE PROCEDURE dbo.Coupon_GetOfferCandidates
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT coupon.Id,
           coupon.ShopId,
           coupon.Code,
           coupon.DiscountType,
           coupon.DiscountValue,
           coupon.MinimumOrder,
           coupon.StartsAt,
           coupon.EndsAt,
           coupon.UsageLimit,
           coupon.IsActive,
           shop.Name AS ShopName,
           (SELECT COUNT_BIG(*)
            FROM   dbo.CouponUsage AS usage
            WHERE  usage.CouponId = coupon.Id
                   AND usage.IsDeleted = @IsDeleted) AS UsageCount
    FROM   dbo.Coupons AS coupon
           LEFT OUTER JOIN
           dbo.Shops AS shop
           ON shop.Id = coupon.ShopId
              AND shop.IsDeleted = @IsDeleted
    WHERE  coupon.IsDeleted = @IsDeleted
           AND coupon.IsActive = 1;
END
