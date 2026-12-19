CREATE PROCEDURE dbo.Cart_GetByUser
(
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT Id,
           UserId
    FROM   dbo.Carts
    WHERE  UserId = @UserId
           AND IsDeleted = @IsDeleted;
END
