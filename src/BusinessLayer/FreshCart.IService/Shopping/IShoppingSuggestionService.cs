using FreshCart.Common.Catalog;
using FreshCart.Common.Shopping;

namespace FreshCart.IService.Shopping;

public interface IShoppingSuggestionService
{
    /// <summary>Returns the caller's explicit preference, defaulting to suggestions disabled.</summary>
    Task<ShoppingPreference> GetAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Saves an explicit opt-in or opt-out for category-based suggestions.</summary>
    Task SetAsync(Guid userId, ShoppingPreference request, CancellationToken cancellationToken = default);

    /// <summary>Deletes the stored recommendation preference and disables future suggestions.</summary>
    Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Returns public available suggestions only when the caller has opted in.</summary>
    Task<IReadOnlyList<Product>> SuggestAsync(Guid userId, CancellationToken cancellationToken = default);
}
