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
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ShoppingAddressGetAll, parameters: new { UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Shopping.Address>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<Entities.Shopping.Address?> GetByIdAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ShoppingAddressGetById, parameters: new { UserId = userId, AddressId = addressId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Shopping.Address>(command);
        }, cancellationToken);
    }

    public async Task CreateAsync(Guid addressId, Guid userId, DTOs.Shopping.AddressInput request, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ShoppingAddressCreate, parameters: new { AddressId = addressId, UserId = userId, request.Label, request.RecipientName, request.Phone, request.AddressLine, request.City, request.PostalCode, request.StateCode, request.DeliveryInstructions, CreatedBy = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task UpdateAsync(Guid userId, Guid addressId, DTOs.Shopping.AddressInput request, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ShoppingAddressUpdate, parameters: new { UserId = userId, AddressId = addressId, request.Label, request.RecipientName, request.Phone, request.AddressLine, request.City, request.PostalCode, request.StateCode, request.DeliveryInstructions, UpdatedBy = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<bool> SetDefaultAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ShoppingAddressSetDefault, parameters: new { UserId = userId, AddressId = addressId, UpdatedBy = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }

    public async Task<bool> SoftDeleteAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ShoppingAddressSoftDelete, parameters: new { UserId = userId, AddressId = addressId, DeletedBy = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }
}
