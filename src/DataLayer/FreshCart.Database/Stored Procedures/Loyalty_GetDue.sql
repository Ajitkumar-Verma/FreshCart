CREATE PROCEDURE dbo.Loyalty_GetDue
(
    @Now DATETIME2 (7),
    @UserId UNIQUEIDENTIFIER=NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   TOP (100) checkState.OrderId
    FROM     dbo.LoyaltyOrderChecks AS checkState
             INNER JOIN
             dbo.Orders AS purchase
             ON purchase.Id = checkState.OrderId
    WHERE    purchase.IsDeleted = @IsDeleted
             AND checkState.NextCheckOn <= @Now
             AND (@UserId IS NULL
                  OR purchase.UserId = @UserId)
    ORDER BY checkState.NextCheckOn, checkState.OrderId;
END
