using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using FreshCart.Common.Exceptions;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FreshCart.Repository.Orders;
public sealed class OrderRepository(IUnitOfWork unitOfWork) : IOrderRepository
{
    public async Task<IReadOnlyList<Entities.Orders.SubstitutionProposal>> GetSubstitutionsAsync(Guid shopOrderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        return (await connection.QueryAsync<Entities.Orders.SubstitutionProposal>(new CommandDefinition(
            commandText: StoredProcedure.OrderRevisionsProposalList,
            parameters: new
            {
                ShopOrderId = shopOrderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        ))).AsList();
    }

    public async Task CreateSubstitutionAsync(Entities.Orders.SubstitutionProposal proposal, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrderRevisionsProposalCreate,
            parameters: new
            {
                proposal.Id,
                proposal.ShopOrderId,
                proposal.OrderItemId,
                proposal.ProductVariantId,
                proposal.OriginalProductName,
                proposal.ProductName,
                proposal.UnitName,
                proposal.Quantity,
                proposal.UnitPrice,
                proposal.Reason,
                proposal.PreviousGrandTotal,
                proposal.ProposedGrandTotal,
                proposal.GstRate,
                proposal.HsnCode,
                ActorUserId = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task<bool> DecideSubstitutionAsync(Guid proposalId, byte status, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.OrderRevisionsProposalDecide,
            new
            {
                Id = proposalId,
                Status = status,
                ActorUserId = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderLookupResult>> SearchAsync(string query, int take, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrdersSearch,
            parameters: new
            {
                Query = query,
                Take = take
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Orders.OrderLookupResult>(command)).AsList();
    }

    public async Task CreateAsync(Entities.Orders.OrderCreateCommand order, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrdersCreate,
            parameters: new
            {
                order.Id,
                order.OrderNumber,
                order.UserId,
                order.AddressId,
                order.OrderStatus,
                order.PaymentStatus,
                order.Subtotal,
                order.DeliveryFee,
                order.DiscountAmount,
                order.GrandTotal,
                order.RewardsRedeemed,
                order.RewardsEligible,
                order.CurrencyCode,
                CreatedBy = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        await connection.ExecuteAsync(command);

        return;
    }

    public async Task<bool> CreateShopOrderAsync(Entities.Orders.ShopOrderCreateCommand shopOrder, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        try
        {
            return await StoredProcedureExecution.ExecuteAsync(
                unitOfWork,
                StoredProcedure.OrdersCreateShopOrder,
                new
                {
                    shopOrder.Id,
                    shopOrder.OrderId,
                    shopOrder.ShopId,
                    ShopBranchId = shopOrder.BranchId,
                    shopOrder.DeliverySlotId,
                    shopOrder.DeliveryDate,
                    shopOrder.DeliveryFee,
                    shopOrder.DeliveryInstructions,
                    CreatedBy = actorUserId
                },
                cancellationToken
            );
        }
        catch (SqlException exception)when (exception.Number == 51020)
        {
            throw new ConflictAppException(AppErrorCodes.DeliverySlotUnavailable);
        }
        catch (SqlException exception)when (exception.Number == 51021)
        {
            throw new ConflictAppException(AppErrorCodes.DeliverySlotCapacityReached);
        }
    }

    public async Task CreateItemAsync(Entities.Orders.OrderItemCreateCommand item, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrdersCreateItem,
            parameters: new
            {
                item.Id,
                item.ShopOrderId,
                item.ProductVariantId,
                item.ProductName,
                item.UnitName,
                item.Origin,
                item.Season,
                item.Grade,
                item.PackedOn,
                item.StorageInstructions,
                item.CertificationName,
                item.CertificationReference,
                item.Quantity,
                item.UnitPrice,
                item.LineTotal,
                item.SubstitutionPreference,
                item.MaximumSubstituteUnitPrice,
                CreatedBy = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task CreatePaymentAsync(Entities.Orders.PaymentCreateCommand payment, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrdersCreatePayment,
            parameters: new
            {
                payment.Id,
                payment.OrderId,
                payment.Method,
                payment.Status,
                payment.Amount,
                payment.GatewayReference,
                CreatedBy = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task<Entities.Orders.PaymentRecord?> GetPaymentByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrdersGetPaymentByOrderId,
            parameters: new
            {
                OrderId = orderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Orders.PaymentRecord>(command);
    }

    public async Task<bool> ConfirmCashPaymentAsync(Guid orderId, string receiptReference, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.OrdersConfirmCashPayment,
            new
            {
                OrderId = orderId,
                ReceiptReference = receiptReference,
                CashOnDeliveryMethod = PaymentMethods.CashOnDelivery,
                PaidStatus = PaymentStatuses.Paid,
                PendingStatus = PaymentStatuses.Pending,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> ConfirmRazorpayPaymentAsync(Guid orderId, string paymentId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.OrdersConfirmRazorpayPayment,
            new
            {
                OrderId = orderId,
                PaymentId = paymentId,
                PaidStatus = PaymentStatuses.Paid,
                PendingStatus = PaymentStatuses.Pending,
                RazorpayMethod = PaymentMethods.Razorpay,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task CreateCouponUsageAsync(Entities.Orders.CouponUsageCreateCommand usage, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrdersCreateCouponUsage,
            parameters: new
            {
                usage.Id,
                usage.CouponId,
                usage.OrderId,
                usage.UserId,
                usage.DiscountAmount,
                CreatedBy = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderSummary>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrdersGetByUser,
            parameters: new
            {
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Orders.OrderSummary>(command)).AsList();
    }

    public async Task<Entities.Orders.OrderSummary?> GetByIdAsync(Guid orderId, Guid? userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrdersGetById,
            parameters: new
            {
                OrderId = orderId,
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Orders.OrderSummary>(command);
    }

    public async Task<IReadOnlyList<Entities.Orders.ShopOrderSummary>> GetShopOrdersAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrdersGetShopOrders,
            parameters: new
            {
                ShopId = shopId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Orders.ShopOrderSummary>(command)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Orders.ShopOrderSummary>> GetShopOrdersByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrdersGetShopOrdersByOrderId,
            parameters: new
            {
                OrderId = orderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Orders.ShopOrderSummary>(command)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderItemSummary>> GetItemsByShopOrderIdAsync(Guid shopOrderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrdersGetItemsByShopOrderId,
            parameters: new
            {
                ShopOrderId = shopOrderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Orders.OrderItemSummary>(command)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderStockLine>> GetStockLinesByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrdersGetStockLinesByOrderId,
            parameters: new
            {
                OrderId = orderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Orders.OrderStockLine>(command)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderStockLine>> GetStockLinesByShopOrderIdAsync(Guid shopOrderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrdersGetStockLinesByShopOrderId,
            parameters: new
            {
                ShopOrderId = shopOrderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Orders.OrderStockLine>(command)).AsList();
    }

    public async Task<Entities.Orders.ShopOrderSummary?> GetShopOrderAsync(Guid shopOrderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrdersGetShopId,
            parameters: new
            {
                ShopOrderId = shopOrderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Orders.ShopOrderSummary>(command);
    }

    public async Task<bool> UpdateShopOrderStatusAsync(Guid shopOrderId, byte status, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.OrdersUpdateShopStatus,
            new
            {
                ShopOrderId = shopOrderId,
                Status = status,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> SetOrderStatusAsync(Guid orderId, byte status, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.OrdersSetOrderStatus,
            new
            {
                OrderId = orderId,
                Status = status,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> SetPaymentStatusAsync(Guid orderId, byte status, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.OrdersSetPaymentStatus,
            new
            {
                OrderId = orderId,
                Status = status,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> SetOrderPaymentStatusAsync(Guid orderId, byte status, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.OrdersSetOrderPaymentStatus,
            new
            {
                OrderId = orderId,
                Status = status,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task CreateStatusHistoryAsync(Guid historyId, Guid orderId, Guid? shopOrderId, byte status, string? note, Guid actorUserId, CancellationToken cancellationToken = default, string? customerNote = null)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.OrdersAddStatusHistory,
            parameters: new
            {
                Id = historyId,
                OrderId = orderId,
                ShopOrderId = shopOrderId,
                Status = status,
                Note = note,
                CustomerNote = customerNote,
                ChangedByUserId = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }
}
