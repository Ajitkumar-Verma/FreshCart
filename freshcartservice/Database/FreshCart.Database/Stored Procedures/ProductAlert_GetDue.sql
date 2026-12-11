CREATE PROCEDURE dbo.ProductAlert_GetDue
(
    @Now DATETIME2 (7)
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   TOP (1) alert.*,
                     state.ProductId,
                     state.ProductName,
                     state.UnitName,
                     state.UnitQuantity,
                     state.CurrentPrice,
                     state.CurrencyCode,
                     state.IsPublic,
                     state.IsAvailable
    FROM     dbo.ProductAlerts AS alert WITH (UPDLOCK, HOLDLOCK)
             INNER JOIN
             dbo.ProductAlertState AS state
             ON state.ProductVariantId = alert.ProductVariantId
             INNER JOIN
             dbo.Users AS account
             ON account.Id = alert.UserId
                AND account.IsDeleted = @IsDeleted
    WHERE    alert.NextCheckOn <= @Now
    ORDER BY alert.NextCheckOn, alert.Id;
END
