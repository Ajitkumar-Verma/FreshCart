using System.Data;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Shopping;

namespace FreshCart.Service.Shopping;

public sealed class ShoppingSuggestionService(ICoreServices coreServices, IShoppingSuggestionRepository suggestions) : ServiceBase(coreServices), IShoppingSuggestionService
{
    public async Task<DTOs.Shopping.ShoppingPreference> GetAsync(Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var preference = await suggestions.GetAsync(unitOfWork, userId) ?? new Entities.Shopping.ShoppingPreference();

        return Mapper.Map<Entities.Shopping.ShoppingPreference, DTOs.Shopping.ShoppingPreference>(preference);
    }

    public async Task DeleteAsync(Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        try
        {
            await suggestions.DeleteAsync(unitOfWork, userId);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<IReadOnlyList<DTOs.Catalog.Product>> SuggestAsync(Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var preference = await suggestions.GetAsync(unitOfWork, userId) ?? new Entities.Shopping.ShoppingPreference();
        if (!preference.RecommendationsEnabled)
        {
            return Array.Empty<DTOs.Catalog.Product>();
        }

        return Mapper.Map<IReadOnlyList<Entities.Catalog.Product>, IReadOnlyList<DTOs.Catalog.Product>>(await suggestions.SuggestAsync(unitOfWork, userId));
    }

    public async Task SetAsync(Guid userId, DTOs.Shopping.ShoppingPreferenceInput request)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            if (await suggestions.GetAsync(unitOfWork, userId) is null)
            {
                await suggestions.CreateAsync(unitOfWork, userId, request.RecommendationsEnabled);
            }
            else
            {
                await suggestions.UpdateAsync(unitOfWork, userId, request.RecommendationsEnabled);
            }

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }
}
