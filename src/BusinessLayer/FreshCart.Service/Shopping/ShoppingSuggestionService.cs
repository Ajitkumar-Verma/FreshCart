using System.Data;
using FreshCart.Common.Catalog;
using FreshCart.Common.Persistence;
using FreshCart.Common.Shopping;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Shopping;

namespace FreshCart.Service.Shopping;
public sealed class ShoppingSuggestionService(IShoppingSuggestionRepository suggestions, IUnitOfWork unitOfWork) : IShoppingSuggestionService
{
    public async Task<ShoppingPreference> GetAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await suggestions.GetAsync(userId, cancellationToken) ?? new ShoppingPreference();
    }

    public Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return suggestions.DeleteAsync(userId, cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> SuggestAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return (await GetAsync(userId, cancellationToken)).RecommendationsEnabled ? await suggestions.SuggestAsync(userId, cancellationToken) : Array.Empty<Product>();
    }

    public async Task SetAsync(Guid userId, ShoppingPreference request, CancellationToken cancellationToken = default)
    {
        await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            if (await suggestions.GetAsync(userId, cancellationToken)is null)
                await suggestions.CreateAsync(userId, request.RecommendationsEnabled, cancellationToken);
            else
                await suggestions.UpdateAsync(userId, request.RecommendationsEnabled, cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
    }
}
