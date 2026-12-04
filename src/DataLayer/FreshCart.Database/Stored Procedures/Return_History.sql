CREATE PROCEDURE dbo.Return_History
    @ReturnId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT   history.Status,
             history.Note,
             history.RefundId,
             COALESCE (account.DisplayName, N'Account') AS ActorName,
             history.CreatedOn
    FROM     dbo.ReturnHistory AS history
             LEFT OUTER JOIN
             dbo.AspNetUsers AS account
             ON account.Id = history.CreatedBy
    WHERE    history.ReturnId = @ReturnId
             AND history.IsDeleted = 0
    ORDER BY history.CreatedOn, history.InternalId;
END;
