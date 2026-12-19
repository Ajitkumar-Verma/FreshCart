namespace FreshCart.Common.Responses.Get.Catalog;

/// <summary>Dedicated response contract for Category.</summary>
public sealed class CategoryResponse
{
    public Guid Id { get; set; }

    public Guid? ParentCategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public int SortOrder { get; set; }

    public bool IsDeleted { get; set; }
}
