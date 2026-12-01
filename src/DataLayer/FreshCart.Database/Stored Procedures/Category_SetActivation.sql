CREATE PROCEDURE dbo.Category_SetActivation
    @CategoryId UNIQUEIDENTIFIER,
    @IsActive BIT,
    @UpdatedBy UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Categories
    SET IsActive = @IsActive,
        UpdatedBy = @UpdatedBy,
        UpdatedOn = SYSUTCDATETIME()
    WHERE Id = @CategoryId
      AND IsDeleted = 0;

    SELECT Id, ParentCategoryId, Name, Slug, IsActive, SortOrder, IsDeleted
    FROM dbo.Categories
    WHERE Id = @CategoryId
      AND IsDeleted = 0;
END;
