using DTOs = FreshCart.Common.Dto;

namespace FreshCart.IService.Shopping;
/// <summary>Manages shopping preferences and product suggestions.</summary>
public interface IShoppingSuggestionService
{
    /// <summary>Returns the caller's explicit preference, defaulting to suggestions disabled.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.ShoppingPreference> GetAsync(Guid userId);

    /// <summary>Saves an explicit opt-in or opt-out for category-based suggestions.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task SetAsync(Guid userId, DTOs.Shopping.ShoppingPreferenceInput request);

    /// <summary>Deletes the stored recommendation preference and disables future suggestions.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid userId);

    /// <summary>Returns public available suggestions only when the caller has opted in.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Catalog.Product>> SuggestAsync(Guid userId);
}
