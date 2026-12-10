using Entities = FreshCart.Common.Entities;
namespace FreshCart.IRepository.Support;
public interface ISupportRepository
{
    /// <summary>Records a quality review outcome without altering attachments or financial records.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="resolution">Resolution.</param>
    /// <param name="note">Note.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task ResolveQualityAsync(Guid caseId, byte resolution, string? note, byte status, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Finds one support case and its ownership context under the current transaction.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Support.SupportCase?> GetAsync(Guid caseId, CancellationToken cancellationToken = default);

    /// <summary>Lists support cases for one customer order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Support.SupportCase>> ByOrderAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Lists only support cases explicitly assigned to one shop shipment.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Support.SupportCase>> ByShopAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one support case in the current unit of work.</summary>
    /// <param name="item">Item.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(Entities.Support.SupportCase item, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Sets one case status without modifying its messages.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task StatusAsync(Guid caseId, byte status, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists attributed messages newest first, with descending insertion order for equal timestamps.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Support.SupportMessage>> MessagesAsync(Guid caseId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one immutable attributed message.</summary>
    /// <param name="item">Item.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task MessageCreateAsync(Entities.Support.SupportMessage item, CancellationToken cancellationToken = default);

    /// <summary>Lists attachment metadata without loading private file contents.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Support.SupportAttachment>> AttachmentsAsync(Guid caseId, CancellationToken cancellationToken = default);

    /// <summary>Finds a private attachment and its case identifier for authorization.</summary>
    /// <param name="id">Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Support.SupportAttachmentFile?> AttachmentGetAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Stores one bounded private attachment in the current transaction.</summary>
    /// <param name="item">Item.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task AttachmentCreateAsync(Entities.Support.SupportAttachmentFile item, Guid actorUserId, CancellationToken cancellationToken = default);
}
