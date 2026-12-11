using Entities = FreshCart.Common.Entities;
using Dapper;
using System.Data;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Support;

namespace FreshCart.Repository.Support;
public sealed class SupportRepository(IUnitOfWork unitOfWork) : ISupportRepository
{
    public async Task ResolveQualityAsync(Guid caseId, byte resolution, string? note, byte status, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.SupportResolveQuality,
            parameters: new
            {
                CaseId = caseId,
                Resolution = resolution,
                Note = note,
                Status = status,
                ActorUserId = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task<Entities.Support.SupportCase?> GetAsync(Guid caseId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.SupportGet,
            parameters: new
            {
                CaseId = caseId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Support.SupportCase>(command);
    }

    public async Task<IReadOnlyList<Entities.Support.SupportCase>> ByOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.SupportByOrder,
            parameters: new
            {
                OrderId = orderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Support.SupportCase>(command)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Support.SupportCase>> ByShopAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.SupportByShop,
            parameters: new
            {
                ShopId = shopId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Support.SupportCase>(command)).AsList();
    }

    public async Task CreateAsync(Entities.Support.SupportCase item, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.SupportCreate,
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
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task StatusAsync(Guid caseId, byte status, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.SupportStatus,
            parameters: new
            {
                CaseId = caseId,
                Status = status,
                ActorUserId = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task<IReadOnlyList<Entities.Support.SupportMessage>> MessagesAsync(Guid caseId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.SupportMessages,
            parameters: new
            {
                CaseId = caseId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Support.SupportMessage>(command)).AsList();
    }

    public async Task MessageCreateAsync(Entities.Support.SupportMessage item, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.SupportMessageCreate,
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
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task<IReadOnlyList<Entities.Support.SupportAttachment>> AttachmentsAsync(Guid caseId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.SupportAttachments,
            parameters: new
            {
                CaseId = caseId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Support.SupportAttachment>(command)).AsList();
    }

    public async Task<Entities.Support.SupportAttachmentFile?> AttachmentGetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.SupportAttachmentGet,
            parameters: new
            {
                Id = id
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Support.SupportAttachmentFile>(command);
    }

    public async Task AttachmentCreateAsync(Entities.Support.SupportAttachmentFile item, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.SupportAttachmentCreate,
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
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }
}
