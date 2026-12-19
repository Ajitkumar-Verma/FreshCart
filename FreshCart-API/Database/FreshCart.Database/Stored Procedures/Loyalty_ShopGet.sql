CREATE PROCEDURE dbo.Loyalty_ShopGet
(
    @ShopId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Enabled
    FROM   dbo.ShopLoyaltyPrograms WITH (UPDLOCK, HOLDLOCK)
    WHERE  ShopId = @ShopId;
END
