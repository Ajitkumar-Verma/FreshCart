CREATE PROCEDURE dbo.Inventory_SetReorderLevel
    @InventoryId UNIQUEIDENTIFIER, @ReorderLevel DECIMAL (12, 3), @ActorUserId UNIQUEIDENTIFIER
AS
BEGIN
    UPDATE dbo.Inventory
    SET    ReorderLevel = @ReorderLevel,
           UpdatedBy    = @ActorUserId,
           UpdatedOn    = SYSUTCDATETIME()
    WHERE  Id = @InventoryId
           AND IsDeleted = 0;
END;
