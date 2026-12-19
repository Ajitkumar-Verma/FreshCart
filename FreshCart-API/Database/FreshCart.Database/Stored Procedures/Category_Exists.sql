CREATE PROCEDURE dbo.Category_Exists
(
    @CategoryId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT CAST (CASE WHEN EXISTS (SELECT 1
                                   FROM   dbo.Categories
                                   WHERE  Id = @CategoryId
                                          AND IsDeleted = @IsDeleted
                                          AND IsActive = 1) THEN 1 ELSE 0 END AS BIT);
END
