using FreshCart.Common.Contracts;
using Entities = FreshCart.Common.Entities;
using Dapper;
using System.Data;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Support;

namespace FreshCart.Repository.Support;
public sealed class SupportRepository : ISupportRepository
{
    public async Task ResolveQualityAsync(IUnitOfWork unitOfWork, Guid caseId, byte resolution, string? note, byte status, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.SupportResolveQuality,
            new
            {
                CaseId = caseId,
                Resolution = resolution,
                Note = note,
                Status = status,
                ActorUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Support.SupportCase?> GetAsync(IUnitOfWork unitOfWork, Guid caseId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Support.SupportCase>(
            StoredProcedures.SupportGet,
            new
            {
                CaseId = caseId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Entities.Support.SupportCase>> ByOrderAsync(IUnitOfWork unitOfWork, Guid orderId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Support.SupportCase>(
            StoredProcedures.SupportByOrder,
            new
            {
                OrderId = orderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public Task<PageResult<Entities.Support.SupportCasePageRecord>> ShopPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid shopId, byte? status)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Support.SupportCasePageRecord>(unitOfWork, StoredProcedures.SupportGetShopPage, page, new { ShopId = shopId, Status = status });
    }

    public async Task<IReadOnlyList<Entities.Support.SupportCase>> ByShopAsync(IUnitOfWork unitOfWork, Guid shopId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Support.SupportCase>(
            StoredProcedures.SupportByShop,
            new
            {
                ShopId = shopId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task CreateAsync(IUnitOfWork unitOfWork, Entities.Support.SupportCase item, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.SupportCreate,
            new
            {
                item.Id,
                item.OrderId,
                item.ShopOrderId,
                item.Subject,
                item.OrderItemId,
                item.IssueType,
                item.AffectedQuantity,
                item.ProductName,
                item.UnitName,
                ActorUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task StatusAsync(IUnitOfWork unitOfWork, Guid caseId, byte status, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.SupportStatus,
            new
            {
                CaseId = caseId,
                Status = status,
                ActorUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Entities.Support.SupportMessage>> MessagesAsync(IUnitOfWork unitOfWork, Guid caseId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Support.SupportMessage>(
            StoredProcedures.SupportMessages,
            new
            {
                CaseId = caseId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task MessageCreateAsync(IUnitOfWork unitOfWork, Entities.Support.SupportMessage item)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.SupportMessageCreate,
            new
            {
                item.Id,
                item.CaseId,
                item.AuthorUserId,
                item.AuthorName,
                item.AuthorRole,
                item.Body
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Entities.Support.SupportAttachment>> AttachmentsAsync(IUnitOfWork unitOfWork, Guid caseId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Support.SupportAttachment>(
            StoredProcedures.SupportAttachments,
            new
            {
                CaseId = caseId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Support.SupportAttachmentFile?> AttachmentGetAsync(IUnitOfWork unitOfWork, Guid id)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Support.SupportAttachmentFile>(
            StoredProcedures.SupportAttachmentGet,
            new
            {
                Id = id
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task AttachmentCreateAsync(IUnitOfWork unitOfWork, Entities.Support.SupportAttachmentFile item, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.SupportAttachmentCreate,
            new
            {
                item.Id,
                item.CaseId,
                item.MessageId,
                item.FileName,
                item.ContentType,
                item.Bytes,
                ActorUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }
}
