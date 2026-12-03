CREATE PROCEDURE dbo.Coupon_GetOfferCandidates
AS
BEGIN
    SET NOCOUNT ON;
    SELECT coupon.Id, coupon.ShopId, coupon.Code, coupon.DiscountType, coupon.DiscountValue,
           coupon.MinimumOrder, coupon.StartsAt, coupon.EndsAt, coupon.UsageLimit, coupon.IsActive,
           shop.Name AS ShopName,
           (SELECT COUNT_BIG(*) FROM dbo.CouponUsage AS usage
            WHERE usage.CouponId = coupon.Id AND usage.IsDeleted = 0) AS UsageCount
    FROM dbo.Coupons AS coupon
    LEFT JOIN dbo.Shops AS shop ON shop.Id = coupon.ShopId AND shop.IsDeleted = 0
    WHERE coupon.IsDeleted = 0 AND coupon.IsActive = 1;
END;
