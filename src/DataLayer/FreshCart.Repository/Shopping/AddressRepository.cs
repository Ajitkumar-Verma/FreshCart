using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;
using System.Data;

namespace FreshCart.Repository.Shopping;
public sealed class AddressRepository(IUnitOfWork unitOfWork) : IAddressRepository
{
    public async Task<IReadOnlyList<Entities.Shopping.Address>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ShoppingAddressGetAll,
            parameters: new
            {
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Shopping.Address>(command)).AsList();
    }

    public async Task<Entities.Shopping.Address?> GetByIdAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ShoppingAddressGetById,
            parameters: new
            {
                UserId = userId,
                AddressId = addressId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Shopping.Address>(command);
    }

    public async Task CreateAsync(Guid addressId, Guid userId, DTOs.Shopping.AddressInput request, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ShoppingAddressCreate,
            parameters: new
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
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task UpdateAsync(Guid userId, Guid addressId, DTOs.Shopping.AddressInput request, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ShoppingAddressUpdate,
            parameters: new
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
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task<bool> SetDefaultAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.ShoppingAddressSetDefault,
            new
            {
                UserId = userId,
                AddressId = addressId,
                UpdatedBy = userId
            },
            cancellationToken
        );
    }

    public async Task<bool> SoftDeleteAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.ShoppingAddressSoftDelete,
            new
            {
                UserId = userId,
                AddressId = addressId,
                DeletedBy = userId
            },
            cancellationToken
        );
    }
}
