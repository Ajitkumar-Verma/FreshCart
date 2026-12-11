CREATE PROCEDURE dbo.Auth_RefreshTokenCreate
(
    @Id UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER,
    @TokenHash CHAR (64),
    @TokenFamilyId UNIQUEIDENTIFIER,
    @ExpiresAt DATETIME2 (7),
    @CreatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.RefreshTokens
    (
        Id,
        UserId,
        TokenHash,
        TokenFamilyId,
        ExpiresAt,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @UserId,
        @TokenHash,
        @TokenFamilyId,
        @ExpiresAt,
        @CreatedBy
    );
END
