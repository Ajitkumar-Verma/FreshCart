using Entities = FreshCart.Common.Entities;

namespace FreshCart.IService.Shopping;
public interface IShoppingSuggestionService
{
    /// <summary>Returns the caller's explicit preference, defaulting to suggestions disabled.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.ShoppingPreference> GetAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Saves an explicit opt-in or opt-out for category-based suggestions.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task SetAsync(Guid userId, Entities.Shopping.ShoppingPreference request, CancellationToken cancellationToken = default);

    /// <summary>Deletes the stored recommendation preference and disables future suggestions.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Returns public available suggestions only when the caller has opted in.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.Product>> SuggestAsync(Guid userId, CancellationToken cancellationToken = default);
}
