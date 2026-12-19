CREATE PROCEDURE dbo.DeliverySlot_Create
(
    @Id UNIQUEIDENTIFIER,
    @ShopBranchId UNIQUEIDENTIFIER,
    @StartsAt TIME,
    @EndsAt TIME,
    @Capacity INT,
    @IsActive BIT,
    @CreatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    INSERT  INTO dbo.DeliverySlots (Id, ShopBranchId, StartsAt, EndsAt, Capacity, IsActive, CreatedBy)
    VALUES                        (@Id, @ShopBranchId, @StartsAt, @EndsAt, @Capacity, @IsActive, @CreatedBy);

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
