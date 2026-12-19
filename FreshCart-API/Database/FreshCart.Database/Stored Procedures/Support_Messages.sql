CREATE PROCEDURE dbo.Support_Messages
(
    @CaseId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   Id,
             CaseId,
             AuthorUserId,
             AuthorName,
             AuthorRole,
             Body,
             CreatedOn
    FROM     dbo.SupportMessages
    WHERE    CaseId = @CaseId
             AND IsDeleted = @IsDeleted
    ORDER BY CreatedOn DESC, InternalId DESC;
END
