using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
namespace FreshCart.IService.Support;
public interface ISupportService
{
    /// <summary>Records an authorized shop or administrator quality review, customer note and retained conversation history.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isAdmin">Is Admin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Support.SupportCaseDetail> ResolveQualityAsync(Guid caseId, DTOs.Support.QualityResolutionInput request, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default);

    /// <summary>Lists order support cases for the purchaser or platform administrator only.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isAdmin">Is Admin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Support.SupportCase>> GetOrderAsync(Guid orderId, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default);

    /// <summary>Lists cases assigned to shipments of a shop the actor may operate.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Support.SupportCase>> GetShopAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates a purchaser-owned order or shipment case with its first attributed message atomically.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Support.SupportCaseDetail> CreateAsync(Guid orderId, DTOs.Support.SupportCreateInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns a participant-authorized case with newest-first messages and stable ordering for equal timestamps.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isAdmin">Is Admin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Support.SupportCaseDetail> GetAsync(Guid caseId, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default);

    /// <summary>Appends an attributed reply to an open case under participant authorization.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isAdmin">Is Admin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Support.SupportCaseDetail> ReplyAsync(Guid caseId, DTOs.Support.SupportMessageInput request, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default);

    /// <summary>Closes or reopens a participant-authorized case while retaining all messages and files.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isAdmin">Is Admin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Support.SupportCaseDetail> SetStatusAsync(Guid caseId, byte status, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default);

    /// <summary>Attaches a bounded, signature-checked PNG, JPEG or PDF privately to the actor's own message.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="messageId">Message Id.</param>
    /// <param name="content">Content.</param>
    /// <param name="contentType">Content Type.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isAdmin">Is Admin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Support.SupportCaseDetail> AttachAsync(Guid caseId, Guid messageId, Stream content, string contentType, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default);

    /// <summary>Downloads a private attachment only after checking the participant's access to its case.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="attachmentId">Attachment Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isAdmin">Is Admin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Support.SupportAttachmentFile> DownloadAsync(Guid caseId, Guid attachmentId, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default);
}
