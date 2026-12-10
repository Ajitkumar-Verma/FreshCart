using FreshCart.Common.Support;

namespace FreshCart.IRepository.Support;

public interface ISupportRepository
{
    /// <summary>Records a quality review outcome without altering attachments or financial records.</summary>
    Task ResolveQualityAsync(Guid caseId, byte resolution, string? note, byte status, Guid actorUserId, CancellationToken cancellationToken = default);
    /// <summary>Finds one support case and its ownership context under the current transaction.</summary>
    Task<SupportCase?> GetAsync(Guid caseId, CancellationToken cancellationToken = default);

    /// <summary>Lists support cases for one customer order.</summary>
    Task<IReadOnlyList<SupportCase>> ByOrderAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Lists only support cases explicitly assigned to one shop shipment.</summary>
    Task<IReadOnlyList<SupportCase>> ByShopAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one support case in the current unit of work.</summary>
    Task CreateAsync(SupportCase item, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Sets one case status without modifying its messages.</summary>
    Task StatusAsync(Guid caseId, byte status, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists attributed messages newest first, with descending insertion order for equal timestamps.</summary>
    Task<IReadOnlyList<SupportMessage>> MessagesAsync(Guid caseId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one immutable attributed message.</summary>
    Task MessageCreateAsync(SupportMessage item, CancellationToken cancellationToken = default);

    /// <summary>Lists attachment metadata without loading private file contents.</summary>
    Task<IReadOnlyList<SupportAttachment>> AttachmentsAsync(Guid caseId, CancellationToken cancellationToken = default);

    /// <summary>Finds a private attachment and its case identifier for authorization.</summary>
    Task<SupportAttachmentFile?> AttachmentGetAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Stores one bounded private attachment in the current transaction.</summary>
    Task AttachmentCreateAsync(SupportAttachmentFile item, Guid actorUserId, CancellationToken cancellationToken = default);
}
