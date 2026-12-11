CREATE PROCEDURE dbo.Coupon_Create
(
    @Id UNIQUEIDENTIFIER,
    @ShopId UNIQUEIDENTIFIER=NULL,
    @Code NVARCHAR (40),
    @DiscountType TINYINT,
    @DiscountValue DECIMAL (10, 2),
    @MinimumOrder DECIMAL (10, 2),
    @StartsAt DATETIME2,
    @EndsAt DATETIME2,
    @UsageLimit INT=NULL,
    @IsActive BIT,
    @CreatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    INSERT  INTO dbo.Coupons (Id, ShopId, Code, DiscountType, DiscountValue, MinimumOrder, StartsAt, EndsAt, UsageLimit, IsActive, CreatedBy)
    VALUES                  (@Id, @ShopId, @Code, @DiscountType, @DiscountValue, @MinimumOrder, @StartsAt, @EndsAt, @UsageLimit, @IsActive, @CreatedBy);

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
