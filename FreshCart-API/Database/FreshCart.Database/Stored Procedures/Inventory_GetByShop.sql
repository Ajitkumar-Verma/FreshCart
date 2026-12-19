CREATE PROCEDURE dbo.Inventory_GetByShop
(
    @ShopId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   inventory.Id,
             inventory.ShopBranchId,
             inventory.ProductVariantId,
             product.Name AS ProductName,
             variant.UnitName AS VariantName,
             inventory.QuantityOnHand,
             CAST (CASE WHEN inventory.QuantityOnHand <= inventory.ReorderLevel THEN 1 ELSE 0 END AS BIT) AS IsLowStock,
             inventory.ReorderLevel
    FROM     dbo.Inventory AS inventory
             INNER JOIN
             dbo.ShopBranches AS branch
             ON branch.Id = inventory.ShopBranchId
             INNER JOIN
             dbo.ProductVariants AS variant
             ON variant.Id = inventory.ProductVariantId
             INNER JOIN
             dbo.Products AS product
             ON product.Id = variant.ProductId
    WHERE    branch.ShopId = @ShopId
             AND branch.IsDeleted = @IsDeleted
             AND inventory.IsDeleted = @IsDeleted
             AND variant.IsDeleted = @IsDeleted
             AND product.IsDeleted = @IsDeleted
    ORDER BY branch.Name, product.Name, variant.UnitName;
END
