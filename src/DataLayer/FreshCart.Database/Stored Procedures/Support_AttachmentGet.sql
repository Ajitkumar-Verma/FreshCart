CREATE PROCEDURE dbo.Support_AttachmentGet
(
    @Id UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT Id,
           CaseId,
           MessageId,
           FileName,
           ContentType,
           Content AS Bytes
    FROM   dbo.SupportAttachments
    WHERE  Id = @Id
           AND IsDeleted = @IsDeleted;
END
