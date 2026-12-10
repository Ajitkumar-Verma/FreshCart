CREATE PROCEDURE dbo.Category_Restore
(
    @Id UNIQUEIDENTIFIER,
    @ParentCategoryId UNIQUEIDENTIFIER=NULL,
    @Name NVARCHAR (100),
    @Slug NVARCHAR (120),
    @IsActive BIT,
    @SortOrder INT,
    @UpdatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Categories
    SET    ParentCategoryId = @ParentCategoryId,
           Name             = @Name,
           Slug             = @Slug,
           IsActive         = @IsActive,
           SortOrder        = @SortOrder,
           IsDeleted = @IsDeleted,
           DeletedBy        = NULL,
           DeletedAt        = NULL,
           UpdatedBy        = @UpdatedBy,
           UpdatedOn        = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND IsDeleted = 1;
    SELECT Id,
           ParentCategoryId,
           Name,
           Slug,
           IsActive,
           SortOrder,
           IsDeleted
    FROM   dbo.Categories
    WHERE  Id = @Id
           AND IsDeleted = @IsDeleted;
END
