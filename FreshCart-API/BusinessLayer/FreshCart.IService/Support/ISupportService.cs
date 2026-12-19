using FreshCart.Common.Contracts;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
namespace FreshCart.IService.Support;
/// <summary>Support cases, messages, attachments and quality reports.</summary>
public interface ISupportService
{
    /// <summary>Records an authorized shop or administrator quality review, customer note and retained conversation history.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isAdmin">Is Admin.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Support.SupportCaseDetail> ResolveQualityAsync(Guid caseId, DTOs.Support.QualityResolutionInput request, Guid actorUserId, bool isAdmin);

    /// <summary>Lists order support cases for the purchaser or platform administrator only.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isAdmin">Is Admin.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Support.SupportCase>> GetOrderAsync(Guid orderId, Guid actorUserId, bool isAdmin);

    /// <summary>Lists cases assigned to shipments of a shop the actor may operate.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Support.SupportCase>> GetShopAsync(Guid shopId, Guid actorUserId);

    /// <summary>Pages the cases assigned to shipments of a shop the actor may operate with server-side search, status filter and sorting.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="request">Page, page size, search text, sort key, direction and filters.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>One page of records with the total number of matches.</returns>
    Task<PageResult<DTOs.Support.SupportCase>> GetShopPageAsync(Guid shopId, DTOs.Support.SupportCasePageInput request, Guid actorUserId);

    /// <summary>Creates a purchaser-owned order or shipment case with its first attributed message atomically.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Support.SupportCaseDetail> CreateAsync(Guid orderId, DTOs.Support.SupportCreateInput request, Guid actorUserId);

    /// <summary>Returns a participant-authorized case with newest-first messages and stable ordering for equal timestamps.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isAdmin">Is Admin.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Support.SupportCaseDetail> GetAsync(Guid caseId, Guid actorUserId, bool isAdmin);

    /// <summary>Appends an attributed reply to an open case under participant authorization.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isAdmin">Is Admin.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Support.SupportCaseDetail> ReplyAsync(Guid caseId, DTOs.Support.SupportMessageInput request, Guid actorUserId, bool isAdmin);

    /// <summary>Closes or reopens a participant-authorized case while retaining all messages and files.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isAdmin">Is Admin.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Support.SupportCaseDetail> SetStatusAsync(Guid caseId, byte status, Guid actorUserId, bool isAdmin);

    /// <summary>Attaches a bounded, signature-checked PNG, JPEG or PDF privately to the actor's own message.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="messageId">Message Id.</param>
    /// <param name="file">The decoded attachment: its declared media type and bytes.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isAdmin">Is Admin.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Support.SupportCaseDetail> AttachAsync(Guid caseId, Guid messageId, DTOs.Files.FileContent file, Guid actorUserId, bool isAdmin);

    /// <summary>Downloads a private attachment only after checking the participant's access to its case.</summary>
    /// <param name="caseId">Case Id.</param>
    /// <param name="attachmentId">Attachment Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isAdmin">Is Admin.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Files.FileContent> DownloadAsync(Guid caseId, Guid attachmentId, Guid actorUserId, bool isAdmin);
}
