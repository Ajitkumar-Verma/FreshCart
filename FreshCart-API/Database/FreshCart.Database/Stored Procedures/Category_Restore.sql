CREATE PROCEDURE dbo.Category_Restore
(
    @Id UNIQUEIDENTIFIER,
    @ParentCategoryId UNIQUEIDENTIFIER=NULL,
    @Name NVARCHAR (100),
    @Slug NVARCHAR (120),
    @IsActive BIT,
    @SortOrder INT,
    @UpdatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    DECLARE @Deleted AS BIT = 1;
    UPDATE dbo.Categories
    SET    ParentCategoryId = @ParentCategoryId,
           Name             = @Name,
           Slug             = @Slug,
           IsActive         = @IsActive,
           SortOrder        = @SortOrder,
           IsDeleted        = @IsDeleted,
           DeletedBy        = NULL,
           DeletedAt        = NULL,
           UpdatedBy        = @UpdatedBy,
           UpdatedOn        = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND IsDeleted = @Deleted;

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
