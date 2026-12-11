CREATE PROCEDURE dbo.Support_MessageCreate
(
    @Id UNIQUEIDENTIFIER,
    @CaseId UNIQUEIDENTIFIER,
    @AuthorUserId UNIQUEIDENTIFIER,
    @AuthorName NVARCHAR (160),
    @AuthorRole NVARCHAR (40),
    @Body NVARCHAR (2000)
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT  dbo.SupportMessages
    (
        Id,
        CaseId,
        AuthorUserId,
        AuthorName,
        AuthorRole,
        Body,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @CaseId,
        @AuthorUserId,
        @AuthorName,
        @AuthorRole,
        @Body,
        @AuthorUserId
    );
END
