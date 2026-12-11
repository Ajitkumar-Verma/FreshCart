using System.Data;
using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Constants;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Auth;
using FreshCart.IRepository.Marketplace;
using FreshCart.IService.Marketplace;

namespace FreshCart.Service.Marketplace;
public sealed class ShopMembershipService(
    IShopMembershipRepository memberships,
    IShopRepository shops,
    IUserRepository users,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IShopMembershipService
{
    public async Task<IReadOnlyList<Entities.Marketplace.ShopMemberCandidate>> SearchCandidatesAsync(Guid shopId, string? query, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);
        var value = LookupQuery.Normalize(query);
        if (value.Length == 0)
            return Array.Empty<Entities.Marketplace.ShopMemberCandidate>();

        return await memberships.SearchCandidatesAsync(shopId, value, LookupPolicy.ResultLimit, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Marketplace.ShopMembership>> GetByShopAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);

        return await memberships.GetByShopAsync(shopId, cancellationToken);
    }

    public async Task<Entities.Marketplace.ShopMembership> AddAsync(Guid shopId, DTOs.Marketplace.ShopMembershipInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);
        var role = NormalizeRole(request.RoleName);
        if (request.UserId == Guid.Empty)
            throw new ValidationAppException();
        var user = await users.GetManagedUserByIdAsync(request.UserId, cancellationToken) ?? throw new ValidationAppException();
        if (await memberships.ExistsAsync(shopId, request.UserId, cancellationToken))
            throw new ConflictAppException(AppErrorCodes.ShopMembershipExists);
        var membership = new Entities.Marketplace.ShopMembership
        {
            Id = UnitOfWork.GeneratePrimaryKey(),
            ShopId = shopId,
            UserId = request.UserId,
            RoleName = role,
            IsActive = true
        };
        var roles = await users.GetRolesAsync(request.UserId, cancellationToken);

        var created = await CreateShopMembershipAndReadAsync(membership, actorUserId, cancellationToken);
        created.UserDisplayName = user.DisplayName;
        created.UserEmail = user.Email;
        created.ApplicationRoles = string.Join(", ", roles);
        created.CanUseShopDesk = roles.Any(role => role is AppRoles.ShopOwner or AppRoles.ShopStaff or AppRoles.PlatformAdmin);

        return created;
    }

    public async Task<Entities.Marketplace.ShopMembership> UpdateAsync(Guid shopId, Guid membershipId, DTOs.Marketplace.ShopMembershipInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);
        var current = await memberships.GetByIdAsync(shopId, membershipId, cancellationToken) ?? throw new NotFoundAppException();
        current.RoleName = NormalizeRole(request.RoleName);
        var updated = await UpdateShopMembershipAndReadAsync(current, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
        updated.UserDisplayName = current.UserDisplayName;
        updated.UserEmail = current.UserEmail;
        updated.ApplicationRoles = current.ApplicationRoles;
        updated.CanUseShopDesk = current.CanUseShopDesk;

        return updated;
    }

    public async Task DeleteAsync(Guid shopId, Guid membershipId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);
        if (!await memberships.SoftDeleteAsync(shopId, membershipId, actorUserId, cancellationToken))
            throw new NotFoundAppException();
    }

    private async Task EnsureCanManageAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (!await shops.CanManageMembershipsAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
    }

    private static string NormalizeRole(string roleName)
    {
        if (string.Equals(roleName?.Trim(), ShopMembershipRoles.Staff, StringComparison.OrdinalIgnoreCase))
            return ShopMembershipRoles.Staff;
        if (string.Equals(roleName?.Trim(), ShopMembershipRoles.Manager, StringComparison.OrdinalIgnoreCase))
            return ShopMembershipRoles.Manager;
        throw new ValidationAppException();
    }

    private async Task<Entities.Marketplace.ShopMembership> CreateShopMembershipAndReadAsync(Entities.Marketplace.ShopMembership membership, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            var changed = await memberships.CreateAsync(membership, actorUserId, cancellationToken);
            if (!changed)
            {
                throw new ConflictAppException();
            }

            Entities.Marketplace.ShopMembership result = Guard.Found(await memberships.GetByIdAsync(membership.ShopId, membership.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }

    private async Task<Entities.Marketplace.ShopMembership?> UpdateShopMembershipAndReadAsync(Entities.Marketplace.ShopMembership membership, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await memberships.GetByIdAsync(membership.ShopId, membership.Id, cancellationToken));

            var changed = await memberships.UpdateAsync(membership, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Marketplace.ShopMembership? result = Guard.Found(await memberships.GetByIdAsync(membership.ShopId, membership.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }
}
