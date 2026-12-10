using FreshCart.Common.Support;

namespace FreshCart.IService.Support;

public interface ISupportService
{
    /// <summary>Records an authorized shop or administrator quality review, customer note and retained conversation history.</summary>
    Task<SupportCaseDetail> ResolveQualityAsync(Guid caseId, QualityResolutionRequest request, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default);
    /// <summary>Lists order support cases for the purchaser or platform administrator only.</summary>
    Task<IReadOnlyList<SupportCase>> GetOrderAsync(Guid orderId, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default);

    /// <summary>Lists cases assigned to shipments of a shop the actor may operate.</summary>
    Task<IReadOnlyList<SupportCase>> GetShopAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates a purchaser-owned order or shipment case with its first attributed message atomically.</summary>
    Task<SupportCaseDetail> CreateAsync(Guid orderId, SupportCreateRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns a participant-authorized case with newest-first messages and stable ordering for equal timestamps.</summary>
    Task<SupportCaseDetail> GetAsync(Guid caseId, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default);

    /// <summary>Appends an attributed reply to an open case under participant authorization.</summary>
    Task<SupportCaseDetail> ReplyAsync(Guid caseId, SupportMessageRequest request, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default);

    /// <summary>Closes or reopens a participant-authorized case while retaining all messages and files.</summary>
    Task<SupportCaseDetail> SetStatusAsync(Guid caseId, byte status, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default);

    /// <summary>Attaches a bounded, signature-checked PNG, JPEG or PDF privately to the actor's own message.</summary>
    Task<SupportCaseDetail> AttachAsync(Guid caseId, Guid messageId, Stream content, string contentType, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default);

    /// <summary>Downloads a private attachment only after checking the participant's access to its case.</summary>
    Task<SupportAttachmentFile> DownloadAsync(Guid caseId, Guid attachmentId, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default);
}
