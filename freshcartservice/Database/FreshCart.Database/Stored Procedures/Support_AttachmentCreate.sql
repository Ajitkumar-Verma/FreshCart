CREATE PROCEDURE dbo.Support_AttachmentCreate
(
    @Id UNIQUEIDENTIFIER,
    @CaseId UNIQUEIDENTIFIER,
    @MessageId UNIQUEIDENTIFIER,
    @FileName NVARCHAR (100),
    @ContentType NVARCHAR (100),
    @Bytes VARBINARY (MAX),
    @ActorUserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT  dbo.SupportAttachments
    (
        Id,
        CaseId,
        MessageId,
        FileName,
        ContentType,
        Content,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @CaseId,
        @MessageId,
        @FileName,
        @ContentType,
        @Bytes,
        @ActorUserId
    );
END
