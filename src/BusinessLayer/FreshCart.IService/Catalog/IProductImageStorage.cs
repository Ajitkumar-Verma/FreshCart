using FreshCart.Common.Catalog;

namespace FreshCart.IService.Catalog;

public interface IProductImageStorage
{
    Task<StoredProductImage> StoreAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default);
    Task DeleteAsync(string url, CancellationToken cancellationToken = default);
}
