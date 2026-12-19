using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Persistence;
namespace FreshCart.IRepository.Shopping;
public interface IAddressRepository
{
    /// <summary>Returns active addresses belonging to a user.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.Address>> GetAllAsync(IUnitOfWork unitOfWork, Guid userId);

    /// <summary>Finds one active address owned by a user.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="addressId">Address Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Address?> GetByIdAsync(IUnitOfWork unitOfWork, Guid userId, Guid addressId);

    /// <summary>Inserts an address row for one user.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="addressId">Address Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(IUnitOfWork unitOfWork, Guid addressId, Guid userId, DTOs.Shopping.AddressInput request);

    /// <summary>Updates the editable fields of one active address.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="addressId">Address Id.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task UpdateAsync(IUnitOfWork unitOfWork, Guid userId, Guid addressId, DTOs.Shopping.AddressInput request);

    /// <summary>Sets one active address as default and clears the other defaults for that user.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="addressId">Address Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SetDefaultAsync(IUnitOfWork unitOfWork, Guid userId, Guid addressId);

    /// <summary>Soft-deletes one active address owned by a user.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="addressId">Address Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid userId, Guid addressId);
}
