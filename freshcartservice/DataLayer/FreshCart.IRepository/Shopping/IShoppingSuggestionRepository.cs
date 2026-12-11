using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Shopping;
public interface IShoppingSuggestionRepository
{
    /// <summary>Reads a customer's suggestion preference or returns null when none is stored.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.ShoppingPreference?> GetAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Creates one customer's explicit suggestion preference.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="enabled">Enabled.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(Guid userId, bool enabled, CancellationToken cancellationToken = default);

    /// <summary>Changes one customer's suggestion preference.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="enabled">Enabled.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task UpdateAsync(Guid userId, bool enabled, CancellationToken cancellationToken = default);

    /// <summary>Deletes the stored suggestion preference, returning the customer to the disabled default.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Returns at most eight currently public stocked products in the opted-in customer's purchased categories.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.Product>> SuggestAsync(Guid userId, CancellationToken cancellationToken = default);
}
