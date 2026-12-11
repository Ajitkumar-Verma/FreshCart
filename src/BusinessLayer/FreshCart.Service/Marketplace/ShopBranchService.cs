using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Marketplace;
using FreshCart.IService.Marketplace;

namespace FreshCart.Service.Marketplace;
public sealed class ShopBranchService(IShopBranchRepository branches, IShopRepository shops, IUnitOfWork unitOfWork, IMapper mapper) : IShopBranchService
{
    public async Task<IReadOnlyList<Entities.Marketplace.ShopBranch>> GetPublicAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        return await branches.GetPublicAsync(shopId, cancellationToken);
    }

    public async Task<Entities.Marketplace.ShopBranch> GetByIdAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);

        return await branches.GetByIdAsync(shopId, branchId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task<Entities.Marketplace.ShopBranch> CreateAsync(Guid shopId, DTOs.Marketplace.ShopBranchInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);
        var branch = BuildShopBranch(request, unitOfWork.CreatePrimaryKey(), shopId);

        return await branches.CreateAsync(branch, actorUserId, cancellationToken);
    }

    public async Task<Entities.Marketplace.ShopBranch> UpdateAsync(Guid shopId, Guid branchId, DTOs.Marketplace.ShopBranchInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);
        _ = await branches.GetByIdAsync(shopId, branchId, cancellationToken) ?? throw new NotFoundAppException();

        return await branches.UpdateAsync(BuildShopBranch(request, branchId, shopId), actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task DeleteAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);
        if (await branches.GetByIdAsync(shopId, branchId, cancellationToken)is null)
            throw new NotFoundAppException();
        if (!await branches.SoftDeleteAsync(shopId, branchId, actorUserId, cancellationToken))
            throw new NotFoundAppException();
    }

    private async Task EnsureCanManageAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
    }

    private Entities.Marketplace.ShopBranch BuildShopBranch(DTOs.Marketplace.ShopBranchInput request, Guid id, Guid shopId)
    {
        var entity = mapper.Map<DTOs.Marketplace.ShopBranchInput, Entities.Marketplace.ShopBranch>(request);
        entity.Id = id;
        entity.ShopId = shopId;

        return entity;
    }
}
