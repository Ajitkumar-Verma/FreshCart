namespace FreshCart.Common.Requests.Delete.Catalog;

/// <summary>Route values accepted by Categories.Delete.</summary>
public sealed class DeleteCategoryRequest
{
    public Guid CategoryId { get; set; }
}
