using FreshCart.Common.Catalog;

namespace FreshCart.IService.Catalog;

public interface IProductImageStorage
{

    /// <summary>Validates and stores an uploaded image, returning its URL and physical path.</summary>
    Task<StoredProductImage> StoreAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default);

    /// <summary>Removes a locally stored image identified by its URL.</summary>
    Task DeleteAsync(string url, CancellationToken cancellationToken = default);
}
