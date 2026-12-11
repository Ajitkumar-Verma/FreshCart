CREATE PROCEDURE dbo.DeliverySlot_Update
(
    @Id UNIQUEIDENTIFIER,
    @ShopBranchId UNIQUEIDENTIFIER,
    @StartsAt TIME,
    @EndsAt TIME,
    @Capacity INT,
    @IsActive BIT,
    @UpdatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE dbo.DeliverySlots
    SET    StartsAt  = @StartsAt,
           EndsAt    = @EndsAt,
           Capacity  = @Capacity,
           IsActive  = @IsActive,
           UpdatedBy = @UpdatedBy,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND ShopBranchId = @ShopBranchId
           AND IsDeleted = @IsDeleted;

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
