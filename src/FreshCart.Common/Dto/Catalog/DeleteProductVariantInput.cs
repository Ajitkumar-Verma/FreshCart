namespace FreshCart.Common.Dto.Catalog;

/// <summary>Application input for ProductVariants.Delete.</summary>
public sealed class DeleteProductVariantInput
{
    public Guid ProductId { get; set; }

    public Guid VariantId { get; set; }
}
