using Dapper;
using System.Data;
using FreshCart.Common.Support;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Support;
namespace FreshCart.Repository.Support;
public sealed class SupportRepository(IUnitOfWork unitOfWork) : ISupportRepository
{
    public async Task ResolveQualityAsync(Guid caseId, byte resolution, string? note, byte status, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(
                commandText: StoredProcedure.Support.ResolveQuality,
                parameters: new { CaseId = caseId, Resolution = resolution, Note = note, Status = status, ActorUserId = actorUserId },
                transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }
    public Task<SupportCase?> GetAsync(Guid caseId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Support.Get,
                    parameters: new
                    {
                        CaseId = caseId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<SupportCase>(command);
            }, cancellationToken);
    }

    public async Task<IReadOnlyList<SupportCase>> ByOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Support.ByOrder,
                    parameters: new
                    {
                        OrderId = orderId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return (await connection.QueryAsync<SupportCase>(command)).AsList();
            }, cancellationToken);
    }

    public async Task<IReadOnlyList<SupportCase>> ByShopAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Support.ByShop,
                    parameters: new
                    {
                        ShopId = shopId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return (await connection.QueryAsync<SupportCase>(command)).AsList();
            }, cancellationToken);
    }

    public async Task CreateAsync(SupportCase item, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Support.Create,
                    parameters: new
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
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                await connection.ExecuteAsync(command);
            }, cancellationToken);
    }

    public async Task StatusAsync(Guid caseId, byte status, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Support.Status,
                    parameters: new
                    {
                        CaseId = caseId,
                        Status = status,
                        ActorUserId = actorUserId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                await connection.ExecuteAsync(command);
            }, cancellationToken);
    }

    public async Task<IReadOnlyList<SupportMessage>> MessagesAsync(Guid caseId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Support.Messages,
                    parameters: new
                    {
                        CaseId = caseId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return (await connection.QueryAsync<SupportMessage>(command)).AsList();
            }, cancellationToken);
    }

    public async Task MessageCreateAsync(SupportMessage item, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Support.MessageCreate,
                    parameters: new
                    {
                        item.Id,
                        item.CaseId,
                        item.AuthorUserId,
                        item.AuthorName,
                        item.AuthorRole,
                        item.Body
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                await connection.ExecuteAsync(command);
            }, cancellationToken);
    }

    public async Task<IReadOnlyList<SupportAttachment>> AttachmentsAsync(Guid caseId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Support.Attachments,
                    parameters: new
                    {
                        CaseId = caseId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return (await connection.QueryAsync<SupportAttachment>(command)).AsList();
            }, cancellationToken);
    }

    public Task<SupportAttachmentFile?> AttachmentGetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Support.AttachmentGet,
                    parameters: new
                    {
                        Id = id
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<SupportAttachmentFile>(command);
            }, cancellationToken);
    }

    public async Task AttachmentCreateAsync(SupportAttachmentFile item, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Support.AttachmentCreate,
                    parameters: new
                    {
                        item.Id,
                        item.CaseId,
                        item.MessageId,
                        item.FileName,
                        item.ContentType,
                        item.Bytes,
                        ActorUserId = actorUserId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                await connection.ExecuteAsync(command);
            }, cancellationToken);
    }

}
