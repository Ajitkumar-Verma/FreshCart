CREATE PROCEDURE dbo.Category_GetByIdForManagement
(
    @CategoryId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id,
           ParentCategoryId,
           Name,
           Slug,
           IsActive,
           SortOrder,
           IsDeleted
    FROM   dbo.Categories
    WHERE  Id = @CategoryId;
END
