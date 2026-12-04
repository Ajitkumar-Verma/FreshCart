CREATE PROCEDURE dbo.Support_Messages
    @CaseId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT   Id,
             CaseId,
             AuthorUserId,
             AuthorName,
             AuthorRole,
             Body,
             CreatedOn
    FROM     dbo.SupportMessages
    WHERE    CaseId = @CaseId
             AND IsDeleted = 0
    ORDER BY CreatedOn DESC, InternalId DESC;
END;
