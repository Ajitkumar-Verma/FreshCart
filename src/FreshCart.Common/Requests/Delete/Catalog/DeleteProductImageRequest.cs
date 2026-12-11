namespace FreshCart.Common.Requests.Delete.Catalog;

/// <summary>Route values accepted by ProductImages.Delete.</summary>
public sealed class DeleteProductImageRequest
{
    public Guid ProductId { get; set; }

    public Guid ImageId { get; set; }
}
