using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using FreshCart.IService.Orders;

namespace FreshCart.Service.Orders;
public sealed class DisputeService(IDisputeRepository disputes, IOrderRepository orders, IUnitOfWork unitOfWork) : IDisputeService
{
    public async Task<Entities.Orders.OrderDispute> CreateAsync(Guid orderId, DTOs.Orders.DisputeInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Trim().Length < DisputeLimits.MinimumReasonLength || request.Reason.Trim().Length > DisputeLimits.MaximumReasonLength)
            throw new ValidationAppException();
        var order = await orders.GetByIdAsync(orderId, actorUserId, cancellationToken) ?? throw new ForbiddenAppException();
        if (order.OrderStatus != OrderStatuses.Delivered)
            throw new ConflictAppException(AppErrorCodes.DisputeOrderNotDelivered);
        if (await disputes.ExistsForOrderAsync(orderId, actorUserId, cancellationToken))
            throw new ConflictAppException(AppErrorCodes.DisputeAlreadyExists);

        return await disputes.CreateAsync(new Entities.Orders.OrderDispute { Id = unitOfWork.CreatePrimaryKey(), OrderId = orderId, RaisedByUserId = actorUserId, Reason = request.Reason.Trim(), Status = DisputeStatuses.Pending }, actorUserId, cancellationToken);
    }

    public Task<IReadOnlyList<Entities.Orders.OrderDispute>> GetPendingAsync(CancellationToken cancellationToken = default)
    {
        return disputes.GetPendingAsync(cancellationToken);
    }

    public async Task<Entities.Orders.OrderDispute> ResolveAsync(Guid disputeId, DTOs.Orders.DisputeResolutionInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var validStatus = request.Status is DisputeStatuses.UnderReview or DisputeStatuses.Resolved or DisputeStatuses.Rejected;
        var requiresResolution = request.Status is DisputeStatuses.Resolved or DisputeStatuses.Rejected;
        if (!validStatus || requiresResolution && string.IsNullOrWhiteSpace(request.Resolution))
            throw new ValidationAppException();

        return await disputes.ResolveAsync(disputeId, request.Status, request.Resolution?.Trim(), actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }
}
