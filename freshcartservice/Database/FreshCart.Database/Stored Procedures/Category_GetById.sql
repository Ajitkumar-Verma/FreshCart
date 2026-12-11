CREATE PROCEDURE dbo.Category_GetById
(
    @CategoryId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT Id,
           ParentCategoryId,
           Name,
           Slug,
           IsActive,
           SortOrder
    FROM   dbo.Categories
    WHERE  Id = @CategoryId
           AND IsDeleted = @IsDeleted
           AND IsActive = 1;
END
