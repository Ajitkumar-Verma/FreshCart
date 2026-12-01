CREATE PROCEDURE dbo.Category_Restore
    @Id UNIQUEIDENTIFIER,
    @ParentCategoryId UNIQUEIDENTIFIER = NULL,
    @Name NVARCHAR(100),
    @Slug NVARCHAR(120),
    @IsActive BIT,
    @SortOrder INT,
    @UpdatedBy UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Categories
    SET ParentCategoryId = @ParentCategoryId,
        Name = @Name,
        Slug = @Slug,
        IsActive = @IsActive,
        SortOrder = @SortOrder,
        IsDeleted = 0,
        DeletedBy = NULL,
        DeletedAt = NULL,
        UpdatedBy = @UpdatedBy,
        UpdatedOn = SYSUTCDATETIME()
    WHERE Id = @Id
      AND IsDeleted = 1;

    SELECT Id, ParentCategoryId, Name, Slug, IsActive, SortOrder, IsDeleted
    FROM dbo.Categories
    WHERE Id = @Id
      AND IsDeleted = 0;
END;
