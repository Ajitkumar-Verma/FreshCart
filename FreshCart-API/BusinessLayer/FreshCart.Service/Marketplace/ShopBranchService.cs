using FreshCart.Common.Contracts;
using System.Data;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Marketplace;
using FreshCart.IService.Marketplace;
using FreshCart.Service.Common;

namespace FreshCart.Service.Marketplace;
public sealed class ShopBranchService(ICoreServices coreServices, IShopBranchRepository branches, IShopRepository shops) : ServiceBase(coreServices), IShopBranchService
{
    public async Task<IReadOnlyList<DTOs.Marketplace.ShopBranch>> GetPublicAsync(Guid shopId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<IReadOnlyList<DTOs.Marketplace.ShopBranch>>(await branches.GetPublicAsync(unitOfWork, shopId));
    }

    public async Task<DTOs.Marketplace.ShopBranch> GetByIdAsync(Guid shopId, Guid branchId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

        return Mapper.Map<DTOs.Marketplace.ShopBranch>(Guard.Found(await branches.GetByIdAsync(unitOfWork, shopId, branchId)));
    }

    public async Task<DTOs.Marketplace.ShopBranch> CreateAsync(Guid shopId, DTOs.Marketplace.ShopBranchInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

            var branch = BuildShopBranch(request, unitOfWork.GeneratePrimaryKey(), shopId);

            var result = await CreateShopBranchAndReadAsync(unitOfWork, branch, actorUserId);

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Marketplace.ShopBranch>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Marketplace.ShopBranch> UpdateAsync(Guid shopId, Guid branchId, DTOs.Marketplace.ShopBranchInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);
            Guard.Found(await branches.GetByIdAsync(unitOfWork, shopId, branchId));

            var result = Guard.Found(await UpdateShopBranchAndReadAsync(unitOfWork, BuildShopBranch(request, branchId, shopId), actorUserId));

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Marketplace.ShopBranch>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteAsync(Guid shopId, Guid branchId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);
            Guard.ThrowIf<NotFoundAppException>(await branches.GetByIdAsync(unitOfWork, shopId, branchId) is null, AppErrorCodes.NotFound);

            Guard.ThrowIfNot<NotFoundAppException>(await branches.SoftDeleteAsync(unitOfWork, shopId, branchId, actorUserId), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Requires that the actor can manage the shop.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="shopId">The shop being managed.</param>
    /// <param name="actorUserId">The acting user.</param>
    private async Task EnsureCanManageAsync(IUnitOfWork unitOfWork, Guid shopId, Guid actorUserId)
    {
        Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageAsync(unitOfWork, shopId, actorUserId), AppErrorCodes.Forbidden);
    }

    /// <summary>Maps a branch request to an entity.</summary>
    /// <param name="request">The branch request.</param>
    /// <param name="id">The branch identifier.</param>
    /// <param name="shopId">The owning shop.</param>
    /// <returns>The branch entity.</returns>
    private Entities.Marketplace.ShopBranch BuildShopBranch(DTOs.Marketplace.ShopBranchInput request, Guid id, Guid shopId)
    {
        var entity = Mapper.Map<DTOs.Marketplace.ShopBranchInput, Entities.Marketplace.ShopBranch>(request);
        entity.Id = id;
        entity.ShopId = shopId;

        return entity;
    }

    /// <summary>Updates a branch and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="branch">The branch values to write.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The updated branch, or null when nothing changed.</returns>
    private async Task<Entities.Marketplace.ShopBranch?> UpdateShopBranchAndReadAsync(IUnitOfWork unitOfWork, Entities.Marketplace.ShopBranch branch, Guid actorUserId)
    {
        Guard.Found(await branches.GetByIdAsync(unitOfWork, branch.ShopId, branch.Id));

        var changed = await branches.UpdateAsync(unitOfWork, branch, actorUserId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await branches.GetByIdAsync(unitOfWork, branch.ShopId, branch.Id));
    }

    /// <summary>Creates a branch and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="branch">The branch to create.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The created branch.</returns>
    private async Task<Entities.Marketplace.ShopBranch> CreateShopBranchAndReadAsync(IUnitOfWork unitOfWork, Entities.Marketplace.ShopBranch branch, Guid actorUserId)
    {
        var changed = await branches.CreateAsync(unitOfWork, branch, actorUserId);
        Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.Conflict);

        return Guard.Found(await branches.GetByIdAsync(unitOfWork, branch.ShopId, branch.Id));
    }

    public async Task<PageResult<DTOs.Marketplace.ShopBranch>> GetManagedPageAsync(Guid shopId, DTOs.Validation.ActivePageInput request, Guid actorUserId)
    {
        var page = PageArguments.From(request, ListSortKeys.ShopBranches);
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

        var rows = await branches.GetManagedPageAsync(unitOfWork, page, shopId, request.IsActive);

        return rows.Map(row => Mapper.Map<DTOs.Marketplace.ShopBranch>(row));
    }
}
