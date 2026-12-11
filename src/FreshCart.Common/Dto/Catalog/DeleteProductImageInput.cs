namespace FreshCart.Common.Dto.Catalog;

/// <summary>Application input for ProductImages.Delete.</summary>
public sealed class DeleteProductImageInput
{
    public Guid ProductId { get; set; }

    public Guid ImageId { get; set; }
}
