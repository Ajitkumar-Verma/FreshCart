CREATE PROCEDURE dbo.Coupon_GetById
(
    @CouponId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT Id,
           ShopId,
           Code,
           DiscountType,
           DiscountValue,
           MinimumOrder,
           StartsAt,
           EndsAt,
           UsageLimit,
           IsActive
    FROM   dbo.Coupons
    WHERE  Id = @CouponId
           AND IsDeleted = @IsDeleted;
END
