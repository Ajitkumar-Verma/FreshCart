CREATE PROCEDURE dbo.ProductAlert_Create
(
    @Id UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER,
    @ProductVariantId UNIQUEIDENTIFIER,
    @StockAlert BIT,
    @PriceAlert BIT,
    @TargetPrice DECIMAL (10, 2),
    @LastPrice DECIMAL (10, 2),
    @LastAvailable BIT,
    @LastCurrencyCode NVARCHAR (3)
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT  dbo.ProductAlerts
    (
        Id,
        UserId,
        ProductVariantId,
        StockAlert,
        PriceAlert,
        TargetPrice,
        LastPrice,
        LastAvailable,
        LastCurrencyCode
    )
    VALUES
    (
        @Id,
        @UserId,
        @ProductVariantId,
        @StockAlert,
        @PriceAlert,
        @TargetPrice,
        @LastPrice,
        @LastAvailable,
        @LastCurrencyCode
    );
END
