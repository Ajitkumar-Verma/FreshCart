using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Persistence;

namespace FreshCart.IRepository.Shopping;
public interface IShoppingSuggestionRepository
{
    /// <summary>Reads a customer's suggestion preference or returns null when none is stored.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.ShoppingPreference?> GetAsync(IUnitOfWork unitOfWork, Guid userId);

    /// <summary>Creates one customer's explicit suggestion preference.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="enabled">Enabled.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(IUnitOfWork unitOfWork, Guid userId, bool enabled);

    /// <summary>Changes one customer's suggestion preference.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="enabled">Enabled.</param>
    /// <returns>The operation result.</returns>
    Task UpdateAsync(IUnitOfWork unitOfWork, Guid userId, bool enabled);

    /// <summary>Deletes the stored suggestion preference, returning the customer to the disabled default.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(IUnitOfWork unitOfWork, Guid userId);

    /// <summary>Returns at most eight currently public stocked products in the opted-in customer's purchased categories.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.Product>> SuggestAsync(IUnitOfWork unitOfWork, Guid userId);
}
