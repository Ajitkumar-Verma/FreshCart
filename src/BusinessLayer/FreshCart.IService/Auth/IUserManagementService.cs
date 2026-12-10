using Responses = FreshCart.Common.Responses;
using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Auth;

namespace FreshCart.IService.Auth;
public interface IUserManagementService
{
    /// <summary>Returns all active accounts, including their assigned roles.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Responses.Get.Auth.ManagedUserResponse>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns one active account or raises a not-found application error.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Responses.Get.Auth.ManagedUserResponse> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Creates an account with an allowed non-administrator role and attempts welcome/verification emails after commit.</summary>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Responses.Get.Auth.ManagedUserResponse> CreateAsync(DTOs.Auth.CreateManagedUserInput request, CancellationToken cancellationToken = default);

    /// <summary>Updates an account profile without changing its role or password.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="updatedBy">Updated By.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Responses.Get.Auth.ManagedUserResponse> UpdateAsync(Guid userId, DTOs.Auth.UpdateManagedUserInput request, Guid updatedBy, CancellationToken cancellationToken = default);

    /// <summary>Allows a platform administrator to grant ShopStaff access while retaining existing roles; repeat requests do not duplicate access.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Responses.Get.Auth.ManagedUserResponse> EnableShopDeskAsync(Guid userId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes an account while preserving its database history.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="deletedBy">Deleted By.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid userId, Guid deletedBy, CancellationToken cancellationToken = default);
}
