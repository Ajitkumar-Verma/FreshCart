using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Contracts;
namespace FreshCart.IService.Shopping;
/// <summary>Manages a customer's saved delivery addresses.</summary>
public interface IAddressService
{
    /// <summary>Returns delivery addresses belonging to the specified user.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Shopping.Address>> GetAllAsync(Guid userId);

    /// <summary>Returns one address belonging to the specified user or raises not found.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="addressId">Address Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Address> GetByIdAsync(Guid userId, Guid addressId);

    /// <summary>Creates an address for the specified user and establishes a default when needed.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Address> CreateAsync(Guid userId, DTOs.Shopping.AddressInput request);

    /// <summary>Updates one address belonging to the specified user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="addressId">Address Id.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Address> UpdateAsync(Guid userId, Guid addressId, DTOs.Shopping.AddressInput request);

    /// <summary>Soft-deletes one address and selects a replacement default when necessary.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="addressId">Address Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid userId, Guid addressId);

    /// <summary>Marks one of the user's addresses as the default delivery address.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="addressId">Address Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Address> SetDefaultAsync(Guid userId, Guid addressId);

    /// <summary>Pages the signed-in user's active delivery addresses with server-side search and sorting.</summary>
    /// <param name="userId">Owner of the addresses.</param>
    /// <param name="request">Page, page size, query, sort, direction.</param>
    /// <returns>One page of addresses with the total number of matches.</returns>
    /// <exception cref="FreshCart.Common.Exceptions.ValidationAppException">The paging values, the sort key, the direction or a filter are not allowed.</exception>
    Task<PageResult<DTOs.Shopping.Address>> GetPageAsync(Guid userId, SortablePageRequest request);
}
