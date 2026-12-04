CREATE PROCEDURE dbo.Support_Attachments
    @CaseId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT   Id,
             CaseId,
             MessageId,
             FileName,
             ContentType,
             DATALENGTH(Content) AS Size,
             CreatedOn
    FROM     dbo.SupportAttachments
    WHERE    CaseId = @CaseId
             AND IsDeleted = 0
    ORDER BY CreatedOn, InternalId;
END;
