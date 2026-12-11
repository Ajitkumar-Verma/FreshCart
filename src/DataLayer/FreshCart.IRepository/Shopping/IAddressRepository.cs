using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
namespace FreshCart.IRepository.Shopping;
public interface IAddressRepository
{
    /// <summary>Returns active addresses belonging to a user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.Address>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Finds one active address owned by a user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="addressId">Address Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Address?> GetByIdAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default);

    /// <summary>Inserts an address row for one user.</summary>
    /// <param name="addressId">Address Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(Guid addressId, Guid userId, DTOs.Shopping.AddressInput request, CancellationToken cancellationToken = default);

    /// <summary>Updates the editable fields of one active address.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="addressId">Address Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task UpdateAsync(Guid userId, Guid addressId, DTOs.Shopping.AddressInput request, CancellationToken cancellationToken = default);

    /// <summary>Sets one active address as default and clears the other defaults for that user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="addressId">Address Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SetDefaultAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one active address owned by a user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="addressId">Address Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default);
}
