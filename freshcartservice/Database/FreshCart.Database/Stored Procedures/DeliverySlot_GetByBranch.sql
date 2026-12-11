CREATE PROCEDURE dbo.DeliverySlot_GetByBranch
(
    @ShopBranchId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   Id,
             ShopBranchId,
             StartsAt,
             EndsAt,
             Capacity,
             IsActive
    FROM     dbo.DeliverySlots
    WHERE    ShopBranchId = @ShopBranchId
             AND IsDeleted = @IsDeleted
    ORDER BY StartsAt;
END
