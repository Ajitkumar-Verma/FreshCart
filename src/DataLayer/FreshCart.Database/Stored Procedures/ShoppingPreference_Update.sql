CREATE PROCEDURE dbo.ShoppingPreference_Update
(
    @UserId UNIQUEIDENTIFIER,
    @RecommendationsEnabled BIT
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.ShoppingPreferences
    SET    RecommendationsEnabled = @RecommendationsEnabled,
           UpdatedOn              = SYSUTCDATETIME()
    WHERE  UserId = @UserId;
END
