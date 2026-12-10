using FreshCart.Common.Shopping;

namespace FreshCart.IService.Shopping;
public interface IAddressService
{
    /// <summary>Returns delivery addresses belonging to the specified user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Address>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Returns one address belonging to the specified user or raises not found.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="addressId">Address Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Address> GetByIdAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default);

    /// <summary>Creates an address for the specified user and establishes a default when needed.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Address> CreateAsync(Guid userId, AddressRequest request, CancellationToken cancellationToken = default);

    /// <summary>Updates one address belonging to the specified user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="addressId">Address Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Address> UpdateAsync(Guid userId, Guid addressId, AddressRequest request, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one address and selects a replacement default when necessary.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="addressId">Address Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default);

    /// <summary>Marks one of the user's addresses as the default delivery address.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="addressId">Address Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Address> SetDefaultAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default);
}
