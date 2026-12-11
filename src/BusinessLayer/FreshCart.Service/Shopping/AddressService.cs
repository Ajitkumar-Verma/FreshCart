using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Shopping;

namespace FreshCart.Service.Shopping;
public sealed class AddressService(
    IAddressRepository addresses,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IAddressService
{
    public async Task<IReadOnlyList<Entities.Shopping.Address>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await addresses.GetAllAsync(userId, cancellationToken);
    }

    public async Task<Entities.Shopping.Address> GetByIdAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await addresses.GetByIdAsync(userId, addressId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task<Entities.Shopping.Address> CreateAsync(Guid userId, DTOs.Shopping.AddressInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var existing = await addresses.GetAllAsync(userId, cancellationToken);
        var addressId = UnitOfWork.GeneratePrimaryKey();
        request.Label = request.Label.Trim();
        request.RecipientName = request.RecipientName.Trim();
        request.Phone = request.Phone.Trim();
        request.AddressLine = request.AddressLine.Trim();
        request.City = request.City.Trim();
        request.PostalCode = request.PostalCode.Trim();
        request.StateCode = string.IsNullOrWhiteSpace(request.StateCode) ? null : request.StateCode.Trim();
        request.DeliveryInstructions = string.IsNullOrWhiteSpace(request.DeliveryInstructions) ? null : request.DeliveryInstructions.Trim();
        await UnitOfWork.BeginAsync(System.Data.IsolationLevel.Serializable, cancellationToken);
        try
        {
            await addresses.CreateAsync(addressId, userId, request, cancellationToken);
            if (request.IsDefault || existing.Count == 0)
                await addresses.SetDefaultAsync(userId, addressId, cancellationToken);
            var created = await GetByIdAsync(userId, addressId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);

            return created;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<Entities.Shopping.Address> UpdateAsync(Guid userId, Guid addressId, DTOs.Shopping.AddressInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var existing = await GetByIdAsync(userId, addressId, cancellationToken);
        request.Label = request.Label.Trim();
        request.RecipientName = request.RecipientName.Trim();
        request.Phone = request.Phone.Trim();
        request.AddressLine = request.AddressLine.Trim();
        request.City = request.City.Trim();
        request.PostalCode = request.PostalCode.Trim();
        request.StateCode = string.IsNullOrWhiteSpace(request.StateCode) ? null : request.StateCode.Trim();
        request.DeliveryInstructions = string.IsNullOrWhiteSpace(request.DeliveryInstructions) ? null : request.DeliveryInstructions.Trim();
        await UnitOfWork.BeginAsync(System.Data.IsolationLevel.Serializable, cancellationToken);
        try
        {
            await addresses.UpdateAsync(userId, addressId, request, cancellationToken);
            if (request.IsDefault && !existing.IsDefault)
                await addresses.SetDefaultAsync(userId, addressId, cancellationToken);
            var updated = await GetByIdAsync(userId, addressId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);

            return updated;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var existing = await GetByIdAsync(userId, addressId, cancellationToken);
        await UnitOfWork.BeginAsync(System.Data.IsolationLevel.Serializable, cancellationToken);
        try
        {
            if (!await addresses.SoftDeleteAsync(userId, addressId, cancellationToken))
                throw new NotFoundAppException();
            if (existing.IsDefault)
            {
                var nextDefault = (await addresses.GetAllAsync(userId, cancellationToken)).FirstOrDefault();
                if (nextDefault is not null)
                    await addresses.SetDefaultAsync(userId, nextDefault.Id, cancellationToken);
            }

            await UnitOfWork.Save(cancellationToken);
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<Entities.Shopping.Address> SetDefaultAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (!await addresses.SetDefaultAsync(userId, addressId, cancellationToken))
            throw new NotFoundAppException();

        return await GetByIdAsync(userId, addressId, cancellationToken);
    }
}
