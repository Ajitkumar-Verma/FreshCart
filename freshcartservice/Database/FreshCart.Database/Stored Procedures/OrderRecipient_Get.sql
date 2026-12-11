CREATE PROCEDURE dbo.OrderRecipient_Get
(
    @OrderId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT customerOrder.UserId,
           customerOrder.AddressId,
           purchaser.DisplayName,
           purchaser.Email
    FROM   dbo.Orders AS customerOrder
           INNER JOIN
           dbo.Users AS purchaser
           ON purchaser.Id = customerOrder.UserId
    WHERE  customerOrder.Id = @OrderId
           AND customerOrder.IsDeleted = @IsDeleted;
END
