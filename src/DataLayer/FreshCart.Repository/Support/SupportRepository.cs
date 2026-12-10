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
            var command = new CommandDefinition(commandText: StoredProcedure.SupportResolveQuality, parameters: new { CaseId = caseId, Resolution = resolution, Note = note, Status = status, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public Task<SupportCase?> GetAsync(Guid caseId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.SupportGet, parameters: new { CaseId = caseId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<SupportCase>(command);
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<SupportCase>> ByOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.SupportByOrder, parameters: new { OrderId = orderId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<SupportCase>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<SupportCase>> ByShopAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.SupportByShop, parameters: new { ShopId = shopId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<SupportCase>(command)).AsList();
        }, cancellationToken);
    }

    public async Task CreateAsync(SupportCase item, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.SupportCreate, parameters: new { item.Id, item.OrderId, item.ShopOrderId, item.Subject, item.OrderItemId, item.IssueType, item.AffectedQuantity, item.ProductName, item.UnitName, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task StatusAsync(Guid caseId, byte status, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.SupportStatus, parameters: new { CaseId = caseId, Status = status, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<SupportMessage>> MessagesAsync(Guid caseId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.SupportMessages, parameters: new { CaseId = caseId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<SupportMessage>(command)).AsList();
        }, cancellationToken);
    }

    public async Task MessageCreateAsync(SupportMessage item, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.SupportMessageCreate, parameters: new { item.Id, item.CaseId, item.AuthorUserId, item.AuthorName, item.AuthorRole, item.Body }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<SupportAttachment>> AttachmentsAsync(Guid caseId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.SupportAttachments, parameters: new { CaseId = caseId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<SupportAttachment>(command)).AsList();
        }, cancellationToken);
    }

    public Task<SupportAttachmentFile?> AttachmentGetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.SupportAttachmentGet, parameters: new { Id = id }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<SupportAttachmentFile>(command);
        }, cancellationToken);
    }

    public async Task AttachmentCreateAsync(SupportAttachmentFile item, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.SupportAttachmentCreate, parameters: new { item.Id, item.CaseId, item.MessageId, item.FileName, item.ContentType, item.Bytes, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }
}
