CREATE PROCEDURE dbo.Purchase_OrderOwner
(
    @OrderId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT UserId
    FROM   dbo.Orders
    WHERE  Id = @OrderId
           AND IsDeleted = @IsDeleted;
END
