using FreshCart.Common.Contracts;
using System.Data;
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
    ICoreServices coreServices,
    IDisputeRepository disputes,
    IOrderRepository orders
)
    : ServiceBase(coreServices), IDisputeService
{
    public async Task<DTOs.Orders.OrderDispute> CreateAsync(Guid orderId, DTOs.Orders.DisputeInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Trim().Length < DisputeLimits.MinimumReasonLength || request.Reason.Trim().Length > DisputeLimits.MaximumReasonLength, AppErrorCodes.Validation);

            var order = Guard.ThrowIfNull<ForbiddenAppException, Entities.Orders.OrderSummary>(await orders.GetByIdAsync(unitOfWork, orderId, actorUserId), AppErrorCodes.Forbidden);
            Guard.ThrowIf<ConflictAppException>(order.OrderStatus != OrderStatuses.Delivered, AppErrorCodes.DisputeOrderNotDelivered);
            Guard.ThrowIf<ConflictAppException>(await disputes.ExistsForOrderAsync(unitOfWork, orderId, actorUserId), AppErrorCodes.DisputeAlreadyExists);

            var dispute = Mapper.Map<Entities.Orders.OrderDispute>(request);
            dispute.Id = unitOfWork.GeneratePrimaryKey();
            dispute.OrderId = orderId;
            dispute.RaisedByUserId = actorUserId;
            dispute.Reason = dispute.Reason.Trim();
            dispute.Status = DisputeStatuses.Pending;

            var result = await CreateOrderDisputeAndReadAsync(unitOfWork, dispute, actorUserId);
            var disputeDto = Mapper.Map<DTOs.Orders.OrderDispute>(result);

            await unitOfWork.Save();

            return disputeDto;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<PageResult<DTOs.Orders.OrderDispute>> GetPendingPageAsync(SortablePageRequest request)
    {
        var page = PageArguments.From(request, ListSortKeys.PendingDisputes);

        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await disputes.GetPendingPageAsync(unitOfWork, page);

        return rows.Map(row => Mapper.Map<Entities.Orders.DisputePageRecord, DTOs.Orders.OrderDispute>(row));
    }

    public async Task<IReadOnlyList<DTOs.Orders.OrderDispute>> GetPendingAsync()
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var pending = await disputes.GetPendingAsync(unitOfWork);

        return Mapper.Map<IReadOnlyList<DTOs.Orders.OrderDispute>>(pending);
    }

    public async Task<DTOs.Orders.OrderDispute> ResolveAsync(Guid disputeId, DTOs.Orders.DisputeResolutionInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var validStatus = request.Status is DisputeStatuses.UnderReview or DisputeStatuses.Resolved or DisputeStatuses.Rejected;
            var requiresResolution = request.Status is DisputeStatuses.Resolved or DisputeStatuses.Rejected;
            Guard.ThrowIf<ValidationAppException>(!validStatus || requiresResolution && string.IsNullOrWhiteSpace(request.Resolution), AppErrorCodes.Validation);

            var result = await ResolveOrderDisputeAndReadAsync(unitOfWork, disputeId, request.Status, request.Resolution?.Trim(), actorUserId);

            var resolved = Mapper.Map<DTOs.Orders.OrderDispute>(Guard.Found(result));

            await unitOfWork.Save();

            return resolved;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Creates a dispute and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="dispute">Dispute to create.</param>
    /// <param name="actorUserId">User creating the dispute.</param>
    /// <returns>The created dispute.</returns>
    private async Task<Entities.Orders.OrderDispute> CreateOrderDisputeAndReadAsync(IUnitOfWork unitOfWork, Entities.Orders.OrderDispute dispute, Guid actorUserId)
    {
        var changed = await disputes.CreateAsync(unitOfWork, dispute, actorUserId);
        Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.Conflict);

        return Guard.Found(await disputes.GetByIdAsync(unitOfWork, dispute.Id));
    }

    /// <summary>Records the resolution of a dispute and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="disputeId">Dispute to resolve.</param>
    /// <param name="status">New dispute status.</param>
    /// <param name="resolution">Resolution text, when provided.</param>
    /// <param name="actorUserId">User resolving the dispute.</param>
    /// <returns>The resolved dispute, or null when nothing was changed.</returns>
    private async Task<Entities.Orders.OrderDispute?> ResolveOrderDisputeAndReadAsync(IUnitOfWork unitOfWork, Guid disputeId, byte status, string? resolution, Guid actorUserId)
    {
        _ = Guard.Found(await disputes.GetByIdAsync(unitOfWork, disputeId));

        var changed = await disputes.ResolveAsync(unitOfWork, disputeId, status, resolution, actorUserId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await disputes.GetByIdAsync(unitOfWork, disputeId));
    }
}
