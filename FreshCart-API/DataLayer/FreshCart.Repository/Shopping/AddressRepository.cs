using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;
using System.Data;
using FreshCart.Common.Contracts;

namespace FreshCart.Repository.Shopping;

public class AddressRepository : IAddressRepository
{
    public async Task<IReadOnlyList<Entities.Shopping.Address>> GetAllAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Shopping.Address>(
            StoredProcedures.ShoppingAddressGetAll,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Shopping.Address?> GetByIdAsync(IUnitOfWork unitOfWork, Guid userId, Guid addressId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Shopping.Address>(
            StoredProcedures.ShoppingAddressGetById,
            new
            {
                UserId = userId,
                AddressId = addressId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreateAsync(IUnitOfWork unitOfWork, Guid addressId, Guid userId, DTOs.Shopping.AddressInput request)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ShoppingAddressCreate,
            new
            {
                AddressId = addressId,
                UserId = userId,
                request.Label,
                request.RecipientName,
                request.Phone,
                request.AddressLine,
                request.City,
                request.PostalCode,
                request.StateCode,
                request.DeliveryInstructions,
                CreatedBy = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task UpdateAsync(IUnitOfWork unitOfWork, Guid userId, Guid addressId, DTOs.Shopping.AddressInput request)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ShoppingAddressUpdate,
            new
            {
                UserId = userId,
                AddressId = addressId,
                request.Label,
                request.RecipientName,
                request.Phone,
                request.AddressLine,
                request.City,
                request.PostalCode,
                request.StateCode,
                request.DeliveryInstructions,
                UpdatedBy = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> SetDefaultAsync(IUnitOfWork unitOfWork, Guid userId, Guid addressId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.ShoppingAddressSetDefault,
            new
            {
                UserId = userId,
                AddressId = addressId,
                UpdatedBy = userId
            });
    }

    public async Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid userId, Guid addressId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.ShoppingAddressSoftDelete,
            new
            {
                UserId = userId,
                AddressId = addressId,
                DeletedBy = userId
            });
    }

    public Task<PageResult<Entities.Shopping.AddressPageRecord>> GetPageAsync(IUnitOfWork unitOfWork, Guid userId, PageArguments page)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Shopping.AddressPageRecord>(unitOfWork, StoredProcedures.ShoppingAddressGetPage, page, new { UserId = userId });
    }
}
