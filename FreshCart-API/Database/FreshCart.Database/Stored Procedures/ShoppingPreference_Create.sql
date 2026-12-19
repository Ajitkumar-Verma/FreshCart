CREATE PROCEDURE dbo.ShoppingPreference_Create
(
    @UserId UNIQUEIDENTIFIER,
    @RecommendationsEnabled BIT
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT  dbo.ShoppingPreferences
    (
        UserId,
        RecommendationsEnabled
    )
    VALUES
    (
        @UserId,
        @RecommendationsEnabled
    );
END
