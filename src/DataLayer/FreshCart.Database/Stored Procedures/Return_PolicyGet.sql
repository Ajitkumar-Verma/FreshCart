CREATE PROCEDURE dbo.Return_PolicyGet
    @ShopId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT PolicyJson
    FROM   dbo.ReturnPolicies WITH (UPDLOCK, HOLDLOCK)
    WHERE  ShopId = @ShopId
           AND IsDeleted = 0;
END;
