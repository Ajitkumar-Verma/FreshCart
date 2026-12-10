CREATE PROCEDURE dbo.Category_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   Id,
             ParentCategoryId,
             Name,
             Slug,
             IsActive,
             SortOrder
    FROM     dbo.Categories
    WHERE    IsDeleted = @IsDeleted
             AND IsActive = 1
    ORDER BY SortOrder, Name, Id;
END
