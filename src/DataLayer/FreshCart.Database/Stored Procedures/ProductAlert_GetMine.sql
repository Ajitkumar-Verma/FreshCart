CREATE PROCEDURE dbo.ProductAlert_GetMine
(
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT   alert.*,
             state.ProductId,
             state.ProductName,
             state.UnitName,
             state.UnitQuantity,
             CASE WHEN state.IsPublic = 1 THEN state.CurrentPrice ELSE alert.LastPrice END AS CurrentPrice,
             CASE WHEN state.IsPublic = 1 THEN state.CurrencyCode ELSE alert.LastCurrencyCode END AS CurrencyCode,
             state.IsPublic,
             state.IsAvailable,
             alert.LastCurrencyCode AS PriceCurrencyCode,
             CONVERT (BIT, CASE WHEN UPPER(state.CurrencyCode) <> UPPER(alert.LastCurrencyCode) THEN 1 ELSE 0 END) AS PricePaused
    FROM     dbo.ProductAlerts AS alert WITH (UPDLOCK, HOLDLOCK)
             INNER JOIN
             dbo.ProductAlertState AS state
             ON state.ProductVariantId = alert.ProductVariantId
    WHERE    alert.UserId = @UserId
    ORDER BY alert.CreatedOn DESC;
END
