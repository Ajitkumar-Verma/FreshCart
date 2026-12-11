CREATE PROCEDURE dbo.Category_Create
(
    @Id UNIQUEIDENTIFIER,
    @ParentCategoryId UNIQUEIDENTIFIER=NULL,
    @Name NVARCHAR (100),
    @Slug NVARCHAR (120),
    @IsActive BIT,
    @SortOrder INT,
    @CreatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    INSERT  INTO dbo.Categories (Id, ParentCategoryId, Name, Slug, IsActive, SortOrder, CreatedBy)
    VALUES                     (@Id, @ParentCategoryId, @Name, @Slug, @IsActive, @SortOrder, @CreatedBy);

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
