namespace FreshCart.Common.Requests.Put.Catalog;

/// <summary>Route values accepted by Categories.Restore.</summary>
public sealed class RestoreCategoryRequest
{
    public Guid CategoryId { get; set; }
}
