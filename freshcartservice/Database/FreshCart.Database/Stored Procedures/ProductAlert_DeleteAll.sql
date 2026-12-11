CREATE PROCEDURE dbo.ProductAlert_DeleteAll
(
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE dbo.ProductAlerts
    WHERE  UserId = @UserId;
END
