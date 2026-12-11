CREATE PROCEDURE dbo.Inventory_Create
(
    @Id UNIQUEIDENTIFIER,
    @ShopBranchId UNIQUEIDENTIFIER,
    @ProductVariantId UNIQUEIDENTIFIER,
    @CreatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    INSERT  INTO dbo.Inventory (Id, ShopBranchId, ProductVariantId, QuantityOnHand, CreatedBy)
    VALUES                    (@Id, @ShopBranchId, @ProductVariantId, 0, @CreatedBy);

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
