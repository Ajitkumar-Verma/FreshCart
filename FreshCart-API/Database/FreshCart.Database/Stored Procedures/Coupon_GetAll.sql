CREATE PROCEDURE dbo.Coupon_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   Id,
             ShopId,
             Code,
             DiscountType,
             DiscountValue,
             MinimumOrder,
             StartsAt,
             EndsAt,
             UsageLimit,
             IsActive
    FROM     dbo.Coupons
    WHERE    IsDeleted = @IsDeleted
             AND IsActive = 1
    ORDER BY CreatedOn DESC;
END
