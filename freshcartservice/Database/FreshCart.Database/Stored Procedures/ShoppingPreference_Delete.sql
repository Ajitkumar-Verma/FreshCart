CREATE PROCEDURE dbo.ShoppingPreference_Delete
(
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE dbo.ShoppingPreferences
    WHERE  UserId = @UserId;
END
