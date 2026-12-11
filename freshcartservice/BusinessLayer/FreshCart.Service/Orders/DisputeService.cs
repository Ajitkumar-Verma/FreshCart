using System.Data;
using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using FreshCart.IService.Orders;

namespace FreshCart.Service.Orders;
public sealed class DisputeService(
    IDisputeRepository disputes,
    IOrderRepository orders,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IDisputeService
{
    public async Task<Entities.Orders.OrderDispute> CreateAsync(Guid orderId, DTOs.Orders.DisputeInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Trim().Length < DisputeLimits.MinimumReasonLength || request.Reason.Trim().Length > DisputeLimits.MaximumReasonLength)
            throw new ValidationAppException();
        var order = await orders.GetByIdAsync(orderId, actorUserId, cancellationToken) ?? throw new ForbiddenAppException();
        if (order.OrderStatus != OrderStatuses.Delivered)
            throw new ConflictAppException(AppErrorCodes.DisputeOrderNotDelivered);
        if (await disputes.ExistsForOrderAsync(orderId, actorUserId, cancellationToken))
            throw new ConflictAppException(AppErrorCodes.DisputeAlreadyExists);

        return await CreateOrderDisputeAndReadAsync(new Entities.Orders.OrderDispute
        {
            Id = UnitOfWork.GeneratePrimaryKey(),
            OrderId = orderId,
            RaisedByUserId = actorUserId,
            Reason = request.Reason.Trim(),
            Status = DisputeStatuses.Pending
        }, actorUserId, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderDispute>> GetPendingAsync(CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await disputes.GetPendingAsync(cancellationToken);
    }

    public async Task<Entities.Orders.OrderDispute> ResolveAsync(Guid disputeId, DTOs.Orders.DisputeResolutionInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var validStatus = request.Status is DisputeStatuses.UnderReview or DisputeStatuses.Resolved or DisputeStatuses.Rejected;
        var requiresResolution = request.Status is DisputeStatuses.Resolved or DisputeStatuses.Rejected;
        if (!validStatus || requiresResolution && string.IsNullOrWhiteSpace(request.Resolution))
            throw new ValidationAppException();

        return await ResolveOrderDisputeAndReadAsync(disputeId, request.Status, request.Resolution?.Trim(), actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    private async Task<Entities.Orders.OrderDispute> CreateOrderDisputeAndReadAsync(Entities.Orders.OrderDispute dispute, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            var changed = await disputes.CreateAsync(dispute, actorUserId, cancellationToken);
            if (!changed)
            {
                throw new ConflictAppException();
            }

            Entities.Orders.OrderDispute result = Guard.Found(await disputes.GetByIdAsync(dispute.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }

    private async Task<Entities.Orders.OrderDispute?> ResolveOrderDisputeAndReadAsync(Guid disputeId, byte status, string? resolution, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await disputes.GetByIdAsync(disputeId, cancellationToken));

            var changed = await disputes.ResolveAsync(disputeId, status, resolution, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Orders.OrderDispute? result = Guard.Found(await disputes.GetByIdAsync(disputeId, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }
}
