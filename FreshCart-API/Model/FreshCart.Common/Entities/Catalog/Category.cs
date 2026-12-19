using FreshCart.Common.Entities.Paging;

namespace FreshCart.Common.Entities.Catalog;
public sealed class Category : PagedRecord
{
    public Guid Id { get; set; }

    public Guid? ParentCategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public int SortOrder { get; set; }

    public bool IsDeleted { get; set; }
}
