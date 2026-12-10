using DTOs = FreshCart.Common.Dto;

namespace FreshCart.IService.Catalog;
public interface IProductImageStorage
{
    /// <summary>Validates and stores an uploaded image, returning its URL and physical path.</summary>
    /// <param name="content">Content.</param>
    /// <param name="fileName">File Name.</param>
    /// <param name="contentType">Content Type.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.StoredProductImage> StoreAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default);

    /// <summary>Removes a locally stored image identified by its URL.</summary>
    /// <param name="url">Url.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(string url, CancellationToken cancellationToken = default);
}
