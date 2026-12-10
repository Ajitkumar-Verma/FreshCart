CREATE PROCEDURE dbo.OrderItem_Revise
(
    @Id UNIQUEIDENTIFIER,
    @ProductVariantId UNIQUEIDENTIFIER,
    @ProductName NVARCHAR (180),
    @UnitName NVARCHAR (40),
    @UnitPrice DECIMAL (10, 2),
    @LineTotal DECIMAL (12, 2),
    @Quantity DECIMAL (10, 3),
    @UpdatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.OrderItems
    SET    ProductVariantId       = @ProductVariantId,
           ProductName            = @ProductName,
           UnitName               = @UnitName,
           UnitPrice              = @UnitPrice,
           LineTotal              = @LineTotal,
           Quantity               = @Quantity,
           Origin                 = CASE WHEN ProductVariantId = @ProductVariantId THEN Origin END,
           Season                 = CASE WHEN ProductVariantId = @ProductVariantId THEN Season END,
           Grade                  = CASE WHEN ProductVariantId = @ProductVariantId THEN Grade END,
           PackedOn               = CASE WHEN ProductVariantId = @ProductVariantId THEN PackedOn END,
           StorageInstructions    = CASE WHEN ProductVariantId = @ProductVariantId THEN StorageInstructions END,
           CertificationName      = CASE WHEN ProductVariantId = @ProductVariantId THEN CertificationName END,
           CertificationReference = CASE WHEN ProductVariantId = @ProductVariantId THEN CertificationReference END,
           UpdatedBy              = @UpdatedBy,
           UpdatedOn              = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND IsDeleted = @IsDeleted;
END
