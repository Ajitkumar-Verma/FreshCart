CREATE PROCEDURE dbo.DeliverySlot_GetById
(
    @ShopBranchId UNIQUEIDENTIFIER,
    @SlotId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT Id,
           ShopBranchId,
           StartsAt,
           EndsAt,
           Capacity,
           IsActive
    FROM   dbo.DeliverySlots
    WHERE  Id = @SlotId
           AND ShopBranchId = @ShopBranchId
           AND IsDeleted = @IsDeleted;
END
