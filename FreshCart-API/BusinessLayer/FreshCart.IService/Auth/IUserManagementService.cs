using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Auth;

namespace FreshCart.IService.Auth;
/// <summary>Platform administration of user accounts and their roles.</summary>
public interface IUserManagementService
{
    /// <summary>Returns all active accounts, including their assigned roles.</summary>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Auth.ManagedUser>> GetAllAsync();

    /// <summary>Returns one active account or raises a not-found application error.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Auth.ManagedUser> GetByIdAsync(Guid userId);

    /// <summary>Creates an account with an allowed non-administrator role and attempts welcome/verification emails after commit.</summary>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Auth.ManagedUser> CreateAsync(DTOs.Auth.CreateManagedUserInput request);

    /// <summary>Updates an account profile without changing its role or password.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="updatedBy">Updated By.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Auth.ManagedUser> UpdateAsync(Guid userId, DTOs.Auth.UpdateManagedUserInput request, Guid updatedBy);

    /// <summary>Allows a platform administrator to grant ShopStaff access while retaining existing roles; repeat requests do not duplicate access.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Auth.ManagedUser> EnableShopDeskAsync(Guid userId, Guid actorUserId);

    /// <summary>Soft-deletes an account while preserving its database history.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="deletedBy">Deleted By.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid userId, Guid deletedBy);
}
