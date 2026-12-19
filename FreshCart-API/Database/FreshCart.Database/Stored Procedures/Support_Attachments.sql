CREATE PROCEDURE dbo.Support_Attachments
(
    @CaseId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   Id,
             CaseId,
             MessageId,
             FileName,
             ContentType,
             DATALENGTH(Content) AS Size,
             CreatedOn
    FROM     dbo.SupportAttachments
    WHERE    CaseId = @CaseId
             AND IsDeleted = @IsDeleted
    ORDER BY CreatedOn, InternalId;
END
