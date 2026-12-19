CREATE PROCEDURE dbo.OrderItem_Create
(
    @Id UNIQUEIDENTIFIER,
    @ShopOrderId UNIQUEIDENTIFIER,
    @ProductVariantId UNIQUEIDENTIFIER,
    @ProductName NVARCHAR (180),
    @UnitName NVARCHAR (40),
    @Quantity DECIMAL (10, 3),
    @UnitPrice DECIMAL (10, 2),
    @LineTotal DECIMAL (12, 2),
    @CreatedBy UNIQUEIDENTIFIER,
    @Origin NVARCHAR (120)=NULL,
    @Season NVARCHAR (80)=NULL,
    @Grade NVARCHAR (80)=NULL,
    @PackedOn DATE=NULL,
    @StorageInstructions NVARCHAR (500)=NULL,
    @CertificationName NVARCHAR (120)=NULL,
    @CertificationReference NVARCHAR (160)=NULL,
    @SubstitutionPreference TINYINT=0,
    @MaximumSubstituteUnitPrice DECIMAL (10, 2)=NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.OrderItems
    (
        Id,
        ShopOrderId,
        ProductVariantId,
        ProductName,
        UnitName,
        Quantity,
        UnitPrice,
        LineTotal,
        CreatedBy,
        Origin,
        Season,
        Grade,
        PackedOn,
        StorageInstructions,
        CertificationName,
        CertificationReference,
        SubstitutionPreference,
        MaximumSubstituteUnitPrice
    )
    VALUES
    (
        @Id,
        @ShopOrderId,
        @ProductVariantId,
        @ProductName,
        @UnitName,
        @Quantity,
        @UnitPrice,
        @LineTotal,
        @CreatedBy,
        @Origin,
        @Season,
        @Grade,
        @PackedOn,
        @StorageInstructions,
        @CertificationName,
        @CertificationReference,
        @SubstitutionPreference,
        @MaximumSubstituteUnitPrice
    );
END
