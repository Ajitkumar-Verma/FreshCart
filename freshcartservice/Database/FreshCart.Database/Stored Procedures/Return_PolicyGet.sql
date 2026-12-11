CREATE PROCEDURE dbo.Return_PolicyGet
(
    @ShopId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT PolicyJson
    FROM   dbo.ReturnPolicies WITH (UPDLOCK, HOLDLOCK)
    WHERE  ShopId = @ShopId
           AND IsDeleted = @IsDeleted;
END
