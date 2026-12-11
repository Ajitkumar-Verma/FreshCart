CREATE PROCEDURE dbo.Loyalty_Ledger
(
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT   TOP (200) entry.Id,
                       entry.OrderId,
                       entry.OrderNumber,
                       entry.Kind,
                       entry.Points,
                       entry.NoteCode,
                       entry.CreatedOn
    FROM     dbo.LoyaltyLedger AS entry
    WHERE    entry.UserId = @UserId
    ORDER BY entry.CreatedOn DESC, entry.Id DESC;
END
