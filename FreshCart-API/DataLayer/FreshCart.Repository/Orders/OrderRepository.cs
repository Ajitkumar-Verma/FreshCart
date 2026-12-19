using FreshCart.Common.Contracts;
using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using FreshCart.Common.Exceptions;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FreshCart.Repository.Orders;
public class OrderRepository : IOrderRepository
{
    public async Task<IReadOnlyList<Entities.Orders.SubstitutionProposal>> GetSubstitutionsAsync(IUnitOfWork unitOfWork, Guid shopOrderId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.SubstitutionProposal>(
            StoredProcedures.OrderRevisionsProposalList,
            new
            {
                ShopOrderId = shopOrderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task CreateSubstitutionAsync(IUnitOfWork unitOfWork, Entities.Orders.SubstitutionProposal proposal, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.OrderRevisionsProposalCreate,
            new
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
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> DecideSubstitutionAsync(IUnitOfWork unitOfWork, Guid proposalId, byte status, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.OrderRevisionsProposalDecide,
            new
            {
                Id = proposalId,
                Status = status,
                ActorUserId = actorUserId
            }
        );
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderLookupResult>> SearchAsync(IUnitOfWork unitOfWork, string query, int take)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.OrderLookupResult>(
            StoredProcedures.OrdersSearch,
            new
            {
                Query = query,
                Take = take
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task CreateAsync(IUnitOfWork unitOfWork, Entities.Orders.OrderCreateCommand order, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.OrdersCreate,
            new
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
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);

        return;
    }

    public async Task<bool> CreateShopOrderAsync(IUnitOfWork unitOfWork, Entities.Orders.ShopOrderCreateCommand shopOrder, Guid actorUserId)
    {
        try
        {
            return await StoredProcedureExecution.ExecuteAsync(
                unitOfWork,
                StoredProcedures.OrdersCreateShopOrder,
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
                }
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

    public async Task CreateItemAsync(IUnitOfWork unitOfWork, Entities.Orders.OrderItemCreateCommand item, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.OrdersCreateItem,
            new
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
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreatePaymentAsync(IUnitOfWork unitOfWork, Entities.Orders.PaymentCreateCommand payment, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.OrdersCreatePayment,
            new
            {
                payment.Id,
                payment.OrderId,
                payment.Method,
                payment.Status,
                payment.Amount,
                payment.GatewayReference,
                CreatedBy = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Orders.PaymentRecord?> GetPaymentByOrderIdAsync(IUnitOfWork unitOfWork, Guid orderId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Orders.PaymentRecord>(
            StoredProcedures.OrdersGetPaymentByOrderId,
            new
            {
                OrderId = orderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ConfirmCashPaymentAsync(IUnitOfWork unitOfWork, Guid orderId, string receiptReference, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.OrdersConfirmCashPayment,
            new
            {
                OrderId = orderId,
                ReceiptReference = receiptReference,
                CashOnDeliveryMethod = PaymentMethods.CashOnDelivery,
                PaidStatus = PaymentStatuses.Paid,
                PendingStatus = PaymentStatuses.Pending,
                UpdatedBy = actorUserId
            }
        );
    }

    public async Task<bool> ConfirmRazorpayPaymentAsync(IUnitOfWork unitOfWork, Guid orderId, string paymentId, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.OrdersConfirmRazorpayPayment,
            new
            {
                OrderId = orderId,
                PaymentId = paymentId,
                PaidStatus = PaymentStatuses.Paid,
                PendingStatus = PaymentStatuses.Pending,
                RazorpayMethod = PaymentMethods.Razorpay,
                UpdatedBy = actorUserId
            }
        );
    }

    public async Task CreateCouponUsageAsync(IUnitOfWork unitOfWork, Entities.Orders.CouponUsageCreateCommand usage, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.OrdersCreateCouponUsage,
            new
            {
                usage.Id,
                usage.CouponId,
                usage.OrderId,
                usage.UserId,
                usage.DiscountAmount,
                CreatedBy = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderSummary>> GetByUserAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.OrderSummary>(
            StoredProcedures.OrdersGetByUser,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Orders.OrderSummary?> GetByIdAsync(IUnitOfWork unitOfWork, Guid orderId, Guid? userId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Orders.OrderSummary>(
            StoredProcedures.OrdersGetById,
            new
            {
                OrderId = orderId,
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public Task<PageResult<Entities.Orders.ShopOrderPageRecord>> GetShopOrderPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid shopId, byte? status)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Orders.ShopOrderPageRecord>(unitOfWork, StoredProcedures.ShopOrderGetPage, page, new { ShopId = shopId, Status = status });
    }

    public async Task<IReadOnlyList<Entities.Orders.ShopOrderSummary>> GetShopOrdersAsync(IUnitOfWork unitOfWork, Guid shopId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.ShopOrderSummary>(
            StoredProcedures.OrdersGetShopOrders,
            new
            {
                ShopId = shopId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Orders.ShopOrderSummary>> GetShopOrdersByOrderIdAsync(IUnitOfWork unitOfWork, Guid orderId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.ShopOrderSummary>(
            StoredProcedures.OrdersGetShopOrdersByOrderId,
            new
            {
                OrderId = orderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderItemSummary>> GetItemsByShopOrderIdAsync(IUnitOfWork unitOfWork, Guid shopOrderId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.OrderItemSummary>(
            StoredProcedures.OrdersGetItemsByShopOrderId,
            new
            {
                ShopOrderId = shopOrderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderStockLine>> GetStockLinesByOrderIdAsync(IUnitOfWork unitOfWork, Guid orderId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.OrderStockLine>(
            StoredProcedures.OrdersGetStockLinesByOrderId,
            new
            {
                OrderId = orderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderStockLine>> GetStockLinesByShopOrderIdAsync(IUnitOfWork unitOfWork, Guid shopOrderId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.OrderStockLine>(
            StoredProcedures.OrdersGetStockLinesByShopOrderId,
            new
            {
                ShopOrderId = shopOrderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Orders.ShopOrderSummary?> GetShopOrderAsync(IUnitOfWork unitOfWork, Guid shopOrderId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Orders.ShopOrderSummary>(
            StoredProcedures.OrdersGetShopId,
            new
            {
                ShopOrderId = shopOrderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> UpdateShopOrderStatusAsync(IUnitOfWork unitOfWork, Guid shopOrderId, byte status, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.OrdersUpdateShopStatus,
            new
            {
                ShopOrderId = shopOrderId,
                Status = status,
                UpdatedBy = actorUserId
            }
        );
    }

    public async Task<bool> SetOrderStatusAsync(IUnitOfWork unitOfWork, Guid orderId, byte status, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.OrdersSetOrderStatus,
            new
            {
                OrderId = orderId,
                Status = status,
                UpdatedBy = actorUserId
            }
        );
    }

    public async Task<bool> SetPaymentStatusAsync(IUnitOfWork unitOfWork, Guid orderId, byte status, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.OrdersSetPaymentStatus,
            new
            {
                OrderId = orderId,
                Status = status,
                UpdatedBy = actorUserId
            }
        );
    }

    public async Task<bool> SetOrderPaymentStatusAsync(IUnitOfWork unitOfWork, Guid orderId, byte status, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.OrdersSetOrderPaymentStatus,
            new
            {
                OrderId = orderId,
                Status = status,
                UpdatedBy = actorUserId
            }
        );
    }

    public async Task CreateStatusHistoryAsync(IUnitOfWork unitOfWork, Guid historyId, Guid orderId, Guid? shopOrderId, byte status, string? note, Guid actorUserId, string? customerNote = null)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.OrdersAddStatusHistory,
            new
            {
                Id = historyId,
                OrderId = orderId,
                ShopOrderId = shopOrderId,
                Status = status,
                Note = note,
                CustomerNote = customerNote,
                ChangedByUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }
}
