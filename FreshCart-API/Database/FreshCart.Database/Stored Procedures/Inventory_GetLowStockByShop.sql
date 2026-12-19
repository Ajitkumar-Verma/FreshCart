CREATE PROCEDURE dbo.Inventory_GetLowStockByShop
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
             inventory.ReorderLevel,
             CAST (1 AS BIT) AS IsLowStock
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
             AND inventory.QuantityOnHand <= inventory.ReorderLevel
             AND variant.IsDeleted = @IsDeleted
             AND product.IsDeleted = @IsDeleted
    ORDER BY inventory.QuantityOnHand, branch.Name, product.Name;
END
