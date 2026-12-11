CREATE PROCEDURE dbo.Return_History
(
    @ReturnId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   history.Status,
             history.Note,
             history.RefundId,
             COALESCE (account.DisplayName, N'Account') AS ActorName,
             history.CreatedOn
    FROM     dbo.ReturnHistory AS history
             LEFT OUTER JOIN
             dbo.Users AS account
             ON account.Id = history.CreatedBy
    WHERE    history.ReturnId = @ReturnId
             AND history.IsDeleted = @IsDeleted
    ORDER BY history.CreatedOn, history.InternalId;
END
