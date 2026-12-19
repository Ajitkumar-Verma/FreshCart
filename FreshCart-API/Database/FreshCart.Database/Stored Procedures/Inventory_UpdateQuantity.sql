CREATE PROCEDURE dbo.Inventory_UpdateQuantity
(
    @InventoryId UNIQUEIDENTIFIER,
    @QuantityChange DECIMAL (12, 3),
    @ChangedByUserId UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE dbo.Inventory
    SET    QuantityOnHand = QuantityOnHand + @QuantityChange,
           UpdatedOn      = SYSUTCDATETIME(),
           UpdatedBy      = @ChangedByUserId
    WHERE  Id = @InventoryId
           AND IsDeleted = @IsDeleted
           AND QuantityOnHand + @QuantityChange >= 0;
    SET @Succeeded = CAST (CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT);
END
