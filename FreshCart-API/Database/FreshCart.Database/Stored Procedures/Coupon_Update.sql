CREATE PROCEDURE dbo.Coupon_Update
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
    @UpdatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE dbo.Coupons
    SET    ShopId        = @ShopId,
           Code          = @Code,
           DiscountType  = @DiscountType,
           DiscountValue = @DiscountValue,
           MinimumOrder  = @MinimumOrder,
           StartsAt      = @StartsAt,
           EndsAt        = @EndsAt,
           UsageLimit    = @UsageLimit,
           IsActive      = @IsActive,
           UpdatedBy     = @UpdatedBy,
           UpdatedOn     = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND IsDeleted = @IsDeleted;

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
