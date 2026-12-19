using FreshCart.Common.Contracts;
using System.Data;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Auth;
using FreshCart.IRepository.Marketplace;
using FreshCart.IService.Marketplace;
using FreshCart.Service.Common;

namespace FreshCart.Service.Marketplace;
public sealed class ShopMembershipService(
    ICoreServices coreServices,
    IShopMembershipRepository memberships,
    IShopRepository shops,
    IUserRepository users) : ServiceBase(coreServices), IShopMembershipService
{
    public async Task<IReadOnlyList<DTOs.Marketplace.ShopMemberCandidate>> SearchCandidatesAsync(Guid shopId, string? query, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

        var value = LookupQuery.Normalize(query);
        if (value.Length == 0)
        {
            return Array.Empty<DTOs.Marketplace.ShopMemberCandidate>();
        }

        return Mapper.Map<IReadOnlyList<DTOs.Marketplace.ShopMemberCandidate>>(await memberships.SearchCandidatesAsync(unitOfWork, shopId, value, LookupPolicy.ResultLimit));
    }

    public async Task<IReadOnlyList<DTOs.Marketplace.ShopMembership>> GetByShopAsync(Guid shopId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

        return Mapper.Map<IReadOnlyList<DTOs.Marketplace.ShopMembership>>(await memberships.GetByShopAsync(unitOfWork, shopId));
    }

    public async Task<DTOs.Marketplace.ShopMembership> AddAsync(Guid shopId, DTOs.Marketplace.ShopMembershipInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

            var role = NormalizeRole(request.RoleName);
            Guard.ThrowIf<ValidationAppException>(request.UserId == Guid.Empty, AppErrorCodes.Validation);

            var user = Guard.ThrowIfNull<ValidationAppException, Entities.Auth.ManagedUserRecord>(await users.GetManagedUserByIdAsync(unitOfWork, request.UserId), AppErrorCodes.Validation);
            Guard.ThrowIf<ConflictAppException>(await memberships.ExistsAsync(unitOfWork, shopId, request.UserId), AppErrorCodes.ShopMembershipExists);

            var membership = new Entities.Marketplace.ShopMembership
            {
                Id = unitOfWork.GeneratePrimaryKey(),
                ShopId = shopId,
                UserId = request.UserId,
                RoleName = role,
                IsActive = true
            };
            var roles = await users.GetRolesAsync(unitOfWork, request.UserId);

            var created = await CreateShopMembershipAndReadAsync(unitOfWork, membership, actorUserId);

            await unitOfWork.Save();

            created.UserDisplayName = user.DisplayName;
            created.UserEmail = user.Email;
            created.ApplicationRoles = string.Join(", ", roles);
            created.CanUseShopDesk = roles.Any(applicationRole => applicationRole is AppRoles.ShopOwner or AppRoles.ShopStaff or AppRoles.PlatformAdmin);

            return Mapper.Map<DTOs.Marketplace.ShopMembership>(created);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Marketplace.ShopMembership> UpdateAsync(Guid shopId, Guid membershipId, DTOs.Marketplace.ShopMembershipInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

            var current = Guard.Found(await memberships.GetByIdAsync(unitOfWork, shopId, membershipId));
            current.RoleName = NormalizeRole(request.RoleName);

            var updated = Guard.Found(await UpdateShopMembershipAndReadAsync(unitOfWork, current, actorUserId));

            await unitOfWork.Save();

            updated.UserDisplayName = current.UserDisplayName;
            updated.UserEmail = current.UserEmail;
            updated.ApplicationRoles = current.ApplicationRoles;
            updated.CanUseShopDesk = current.CanUseShopDesk;

            return Mapper.Map<DTOs.Marketplace.ShopMembership>(updated);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteAsync(Guid shopId, Guid membershipId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

            Guard.ThrowIfNot<NotFoundAppException>(await memberships.SoftDeleteAsync(unitOfWork, shopId, membershipId, actorUserId), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Requires that the actor can manage the memberships of the shop.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="shopId">The shop being managed.</param>
    /// <param name="actorUserId">The acting user.</param>
    private async Task EnsureCanManageAsync(IUnitOfWork unitOfWork, Guid shopId, Guid actorUserId)
    {
        Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageMembershipsAsync(unitOfWork, shopId, actorUserId), AppErrorCodes.Forbidden);
    }

    /// <summary>Resolves a submitted membership role to its canonical name.</summary>
    /// <param name="roleName">The submitted role name.</param>
    /// <returns>The canonical shop membership role.</returns>
    private static string NormalizeRole(string roleName)
    {
        if (string.Equals(roleName?.Trim(), ShopMembershipRoles.Staff, StringComparison.OrdinalIgnoreCase))
        {
            return ShopMembershipRoles.Staff;
        }

        if (string.Equals(roleName?.Trim(), ShopMembershipRoles.Manager, StringComparison.OrdinalIgnoreCase))
        {
            return ShopMembershipRoles.Manager;
        }

        throw new ValidationAppException();
    }

    /// <summary>Creates a membership and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="membership">The membership to create.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The created membership.</returns>
    private async Task<Entities.Marketplace.ShopMembership> CreateShopMembershipAndReadAsync(IUnitOfWork unitOfWork, Entities.Marketplace.ShopMembership membership, Guid actorUserId)
    {
        var changed = await memberships.CreateAsync(unitOfWork, membership, actorUserId);
        Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.Conflict);

        return Guard.Found(await memberships.GetByIdAsync(unitOfWork, membership.ShopId, membership.Id));
    }

    /// <summary>Updates a membership and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="membership">The membership values to write.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The updated membership, or null when nothing changed.</returns>
    private async Task<Entities.Marketplace.ShopMembership?> UpdateShopMembershipAndReadAsync(IUnitOfWork unitOfWork, Entities.Marketplace.ShopMembership membership, Guid actorUserId)
    {
        Guard.Found(await memberships.GetByIdAsync(unitOfWork, membership.ShopId, membership.Id));

        var changed = await memberships.UpdateAsync(unitOfWork, membership, actorUserId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await memberships.GetByIdAsync(unitOfWork, membership.ShopId, membership.Id));
    }

    public async Task<PageResult<DTOs.Marketplace.ShopMembership>> GetPageAsync(Guid shopId, SortablePageRequest request, Guid actorUserId)
    {
        var page = PageArguments.From(request, ListSortKeys.ShopMemberships);
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

        var rows = await memberships.GetPageAsync(unitOfWork, page, shopId);

        return rows.Map(row => Mapper.Map<DTOs.Marketplace.ShopMembership>(row));
    }
}
