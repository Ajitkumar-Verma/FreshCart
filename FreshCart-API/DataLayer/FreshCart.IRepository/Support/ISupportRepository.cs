using FreshCart.Common.Contracts;
using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;
namespace FreshCart.IRepository.Support;
public interface ISupportRepository
{
    /// <summary>Records a quality review outcome without altering attachments or financial records.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="caseId">Case Id.</param>
    /// <param name="resolution">Resolution.</param>
    /// <param name="note">Note.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task ResolveQualityAsync(IUnitOfWork unitOfWork, Guid caseId, byte resolution, string? note, byte status, Guid actorUserId);

    /// <summary>Finds one support case and its ownership context under the current transaction.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="caseId">Case Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Support.SupportCase?> GetAsync(IUnitOfWork unitOfWork, Guid caseId);

    /// <summary>Lists support cases for one customer order.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Support.SupportCase>> ByOrderAsync(IUnitOfWork unitOfWork, Guid orderId);

    /// <summary>Lists only support cases explicitly assigned to one shop shipment.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Support.SupportCase>> ByShopAsync(IUnitOfWork unitOfWork, Guid shopId);

    /// <summary>Pages the support cases of one shop already authorized by the service; search, filters, order and one page come from one procedure that also counts the matches.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">Validated page, search text and sort.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="status">Status filter, or null for every status.</param>
    /// <returns>One page of rows with the total match count.</returns>
    Task<PageResult<Entities.Support.SupportCasePageRecord>> ShopPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid shopId, byte? status);

    /// <summary>Inserts one support case in the current unit of work.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="item">Item.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(IUnitOfWork unitOfWork, Entities.Support.SupportCase item, Guid actorUserId);

    /// <summary>Sets one case status without modifying its messages.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="caseId">Case Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task StatusAsync(IUnitOfWork unitOfWork, Guid caseId, byte status, Guid actorUserId);

    /// <summary>Lists attributed messages newest first, with descending insertion order for equal timestamps.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="caseId">Case Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Support.SupportMessage>> MessagesAsync(IUnitOfWork unitOfWork, Guid caseId);

    /// <summary>Inserts one immutable attributed message.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="item">Item.</param>
    /// <returns>The operation result.</returns>
    Task MessageCreateAsync(IUnitOfWork unitOfWork, Entities.Support.SupportMessage item);

    /// <summary>Lists attachment metadata without loading private file contents.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="caseId">Case Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Support.SupportAttachment>> AttachmentsAsync(IUnitOfWork unitOfWork, Guid caseId);

    /// <summary>Finds a private attachment and its case identifier for authorization.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="id">Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Support.SupportAttachmentFile?> AttachmentGetAsync(IUnitOfWork unitOfWork, Guid id);

    /// <summary>Stores one bounded private attachment in the current transaction.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="item">Item.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task AttachmentCreateAsync(IUnitOfWork unitOfWork, Entities.Support.SupportAttachmentFile item, Guid actorUserId);
}
