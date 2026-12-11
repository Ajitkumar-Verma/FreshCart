CREATE PROCEDURE dbo.Category_GetAllForManagement
AS
BEGIN
    SET NOCOUNT ON;

    SELECT   Id,
             ParentCategoryId,
             Name,
             Slug,
             IsActive,
             SortOrder,
             IsDeleted
    FROM     dbo.Categories
    ORDER BY SortOrder, Name, Id;
END
