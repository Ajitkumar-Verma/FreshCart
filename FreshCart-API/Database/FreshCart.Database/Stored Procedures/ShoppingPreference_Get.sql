CREATE PROCEDURE dbo.ShoppingPreference_Get
(
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT RecommendationsEnabled
    FROM   dbo.ShoppingPreferences WITH (UPDLOCK, HOLDLOCK)
    WHERE  UserId = @UserId;
END
