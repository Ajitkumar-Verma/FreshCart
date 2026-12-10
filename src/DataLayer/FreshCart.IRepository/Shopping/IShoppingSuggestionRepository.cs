using FreshCart.Common.Catalog;
using FreshCart.Common.Shopping;

namespace FreshCart.IRepository.Shopping;

public interface IShoppingSuggestionRepository
{
    /// <summary>Reads a customer's suggestion preference or returns null when none is stored.</summary>
    Task<ShoppingPreference?> GetAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Creates one customer's explicit suggestion preference.</summary>
    Task CreateAsync(Guid userId, bool enabled, CancellationToken cancellationToken = default);

    /// <summary>Changes one customer's suggestion preference.</summary>
    Task UpdateAsync(Guid userId, bool enabled, CancellationToken cancellationToken = default);

    /// <summary>Deletes the stored suggestion preference, returning the customer to the disabled default.</summary>
    Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Returns at most eight currently public stocked products in the opted-in customer's purchased categories.</summary>
    Task<IReadOnlyList<Product>> SuggestAsync(Guid userId, CancellationToken cancellationToken = default);
}
