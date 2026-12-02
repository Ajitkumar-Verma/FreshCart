CREATE PROCEDURE dbo.OrderRecipient_Get
    @OrderId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT customerOrder.UserId, customerOrder.AddressId, purchaser.DisplayName, purchaser.Email
    FROM dbo.Orders AS customerOrder
    INNER JOIN dbo.AspNetUsers AS purchaser ON purchaser.Id = customerOrder.UserId
    WHERE customerOrder.Id = @OrderId AND customerOrder.IsDeleted = 0;
END;

