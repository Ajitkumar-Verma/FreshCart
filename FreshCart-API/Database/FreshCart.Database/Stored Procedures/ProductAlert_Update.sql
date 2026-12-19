CREATE PROCEDURE dbo.ProductAlert_Update
(
    @Id UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER,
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

    UPDATE dbo.ProductAlerts
    SET    StockAlert       = @StockAlert,
           PriceAlert       = @PriceAlert,
           TargetPrice      = @TargetPrice,
           LastPrice        = @LastPrice,
           LastAvailable    = @LastAvailable,
           LastCurrencyCode = @LastCurrencyCode,
           UpdatedOn        = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND UserId = @UserId;
END
