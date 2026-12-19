namespace FreshCart.Common.Requests.Delete.Catalog;

/// <summary>Route values accepted by ProductVariants.Delete.</summary>
public sealed class DeleteProductVariantRequest
{
    public Guid ProductId { get; set; }

    public Guid VariantId { get; set; }
}
