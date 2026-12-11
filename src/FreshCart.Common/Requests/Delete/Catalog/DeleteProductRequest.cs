namespace FreshCart.Common.Requests.Delete.Catalog;

/// <summary>Route values accepted by Products.Delete.</summary>
public sealed class DeleteProductRequest
{
    public Guid ProductId { get; set; }
}
