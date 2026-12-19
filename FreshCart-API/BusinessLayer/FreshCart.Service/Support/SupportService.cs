using FreshCart.Common.Contracts;
using System.Data;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Auth;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Orders;
using FreshCart.IRepository.Support;
using FreshCart.IService.Notifications;
using FreshCart.IService.Support;

namespace FreshCart.Service.Support;
public sealed class SupportService(
    ICoreServices coreServices,
    ISupportRepository support,
    IOrderRepository orders,
    IShopRepository shops,
    IUserRepository users,
    IOrderNotificationService notifications
)
    : ServiceBase(coreServices), ISupportService
{
    public async Task<IReadOnlyList<DTOs.Support.SupportCase>> GetOrderAsync(Guid orderId, Guid actorUserId, bool isAdmin)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, isAdmin ? null : actorUserId));

        return Mapper.Map<IReadOnlyList<Entities.Support.SupportCase>, IReadOnlyList<DTOs.Support.SupportCase>>(await support.ByOrderAsync(unitOfWork, orderId));
    }

    public async Task<PageResult<DTOs.Support.SupportCase>> GetShopPageAsync(Guid shopId, DTOs.Support.SupportCasePageInput request, Guid actorUserId)
    {
        var page = PageArguments.From(request, ListSortKeys.ShopSupportCases);

        await using var unitOfWork = await InitialiseUnitOfWork();

        Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageAsync(unitOfWork, shopId, actorUserId), AppErrorCodes.Forbidden);

        var rows = await support.ShopPageAsync(unitOfWork, page, shopId, request.Status);

        return rows.Map(row => Mapper.Map<Entities.Support.SupportCasePageRecord, DTOs.Support.SupportCase>(row));
    }

    public async Task<IReadOnlyList<DTOs.Support.SupportCase>> GetShopAsync(Guid shopId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageAsync(unitOfWork, shopId, actorUserId), AppErrorCodes.Forbidden);

        return Mapper.Map<IReadOnlyList<Entities.Support.SupportCase>, IReadOnlyList<DTOs.Support.SupportCase>>(await support.ByShopAsync(unitOfWork, shopId));
    }

    public async Task<DTOs.Support.SupportCaseDetail> CreateAsync(Guid orderId, DTOs.Support.SupportCreateInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, actorUserId));
            if (request.ShopOrderId.HasValue)
            {
                var shipment = Guard.Found(await orders.GetShopOrderAsync(unitOfWork, request.ShopOrderId.Value));
                Guard.ThrowIf<NotFoundAppException>(shipment.OrderId != orderId, AppErrorCodes.NotFound);
            }

            Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(request.Subject) || request.Subject.Trim().Length < 3 || request.Subject.Length > 200, AppErrorCodes.Validation);

            var item = Mapper.Map<Entities.Support.SupportCase>(request);
            item.Id = unitOfWork.GeneratePrimaryKey();
            item.OrderId = orderId;
            item.Subject = request.Subject.Trim();
            item.CustomerUserId = actorUserId;
            if (request.OrderItemId.HasValue || request.IssueType.HasValue || request.AffectedQuantity.HasValue)
            {
                Guard.ThrowIf<ValidationAppException>(!request.OrderItemId.HasValue || !request.IssueType.HasValue || !request.AffectedQuantity.HasValue || !request.ShopOrderId.HasValue || request.IssueType is < QualityIssuePolicy.Damaged or > QualityIssuePolicy.WrongItem, AppErrorCodes.Validation);

                var shipment = Guard.Found(await orders.GetShopOrderAsync(unitOfWork, request.ShopOrderId!.Value));
                Guard.ThrowIf<ConflictAppException>(shipment.Status != OrderStatuses.Delivered, AppErrorCodes.QualityReportInvalid);

                var line = Guard.Found((await orders.GetItemsByShopOrderIdAsync(unitOfWork, shipment.Id)).SingleOrDefault(line => line.Id == request.OrderItemId!.Value));

                var reported = (await support.ByOrderAsync(unitOfWork, orderId)).Where(report => report.OrderItemId == line.Id && report.Status == SupportPolicy.Open).Sum(report => report.AffectedQuantity ?? 0);
                var quantity = request.AffectedQuantity!.Value;
                Guard.ThrowIf<ConflictAppException>(quantity <= 0 || quantity > line.Quantity - reported || decimal.Round(quantity, 3) != quantity, AppErrorCodes.QualityReportInvalid);

                item.OrderItemId = line.Id;
                item.IssueType = request.IssueType;
                item.AffectedQuantity = quantity;
                item.ProductName = line.ProductName;
                item.UnitName = line.UnitName;
            }

            await support.CreateAsync(unitOfWork, item, actorUserId);

            await AddMessageAsync(unitOfWork, item, request.Message, actorUserId, false);

            var result = Mapper.Map<Entities.Support.SupportCaseDetail, DTOs.Support.SupportCaseDetail>(await GetDetailAsync(unitOfWork, item.Id, actorUserId, false));

            await unitOfWork.Save();

            return result;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Support.SupportCaseDetail> GetAsync(Guid caseId, Guid actorUserId, bool isAdmin)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<Entities.Support.SupportCaseDetail, DTOs.Support.SupportCaseDetail>(await GetDetailAsync(unitOfWork, caseId, actorUserId, isAdmin));
    }

    public async Task<DTOs.Support.SupportCaseDetail> ReplyAsync(Guid caseId, DTOs.Support.SupportMessageInput request, Guid actorUserId, bool isAdmin)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var item = await EnsureCaseAsync(unitOfWork, caseId, actorUserId, isAdmin);
            Guard.ThrowIf<ConflictAppException>(item.Status != SupportPolicy.Open, SupportPolicy.CaseClosed);

            await AddMessageAsync(unitOfWork, item, request.Body, actorUserId, isAdmin);

            var result = Mapper.Map<Entities.Support.SupportCaseDetail, DTOs.Support.SupportCaseDetail>(await GetDetailAsync(unitOfWork, caseId, actorUserId, isAdmin));

            await unitOfWork.Save();

            return result;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Support.SupportCaseDetail> SetStatusAsync(Guid caseId, byte status, Guid actorUserId, bool isAdmin)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var item = await EnsureCaseAsync(unitOfWork, caseId, actorUserId, isAdmin);
            Guard.ThrowIfNot<ValidationAppException>(status is SupportPolicy.Open or SupportPolicy.Closed, AppErrorCodes.Validation);

            if (item.Status != status)
            {
                Guard.ThrowIf<ConflictAppException>(item.IssueType.HasValue && status == SupportPolicy.Closed && actorUserId != item.CustomerUserId, AppErrorCodes.QualityReviewRequired);

                if (item.IssueType.HasValue && status == SupportPolicy.Open)
                {
                    await support.ResolveQualityAsync(unitOfWork, caseId, 0, null, status, actorUserId);

                    await AddMessageAsync(unitOfWork, item, "Quality case reopened for further review.", actorUserId, isAdmin);
                }
                else
                {
                    await support.StatusAsync(unitOfWork, caseId, status, actorUserId);

                    if (item.IssueType.HasValue)
                    {
                        await AddMessageAsync(unitOfWork, item, "Quality report closed by the customer.", actorUserId, isAdmin);
                    }
                }
            }

            var result = Mapper.Map<Entities.Support.SupportCaseDetail, DTOs.Support.SupportCaseDetail>(await GetDetailAsync(unitOfWork, caseId, actorUserId, isAdmin));

            await unitOfWork.Save();

            return result;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Support.SupportCaseDetail> ResolveQualityAsync(Guid caseId, DTOs.Support.QualityResolutionInput request, Guid actorUserId, bool isAdmin)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var item = await EnsureCaseAsync(unitOfWork, caseId, actorUserId, isAdmin);
            Guard.ThrowIfNot<ConflictAppException>(item.IssueType.HasValue, SupportPolicy.CaseClosed);

            Guard.ThrowIf<ForbiddenAppException>(!isAdmin && (!item.ShopId.HasValue || !await shops.CanManageAsync(unitOfWork, item.ShopId.Value, actorUserId)), AppErrorCodes.Forbidden);

            Guard.ThrowIf<ValidationAppException>(request.Resolution is < QualityIssuePolicy.Resolved or > QualityIssuePolicy.Escalated || string.IsNullOrWhiteSpace(request.Note) || request.Note.Trim().Length < 5 || request.Note.Length > 1000, AppErrorCodes.Validation);

            var note = request.Note.Trim();
            if (item.Resolution != request.Resolution || item.ResolutionNote != note)
            {
                Guard.ThrowIf<ConflictAppException>(item.Status != SupportPolicy.Open, SupportPolicy.CaseClosed);

                var status = request.Resolution == QualityIssuePolicy.Escalated ? SupportPolicy.Open : SupportPolicy.Closed;

                await support.ResolveQualityAsync(unitOfWork, caseId, request.Resolution, note, status, actorUserId);

                var outcome = request.Resolution switch
                {
                    QualityIssuePolicy.Resolved => "Resolved",
                    QualityIssuePolicy.Declined => "Declined",
                    _ => "Escalated for further review"
                };

                await AddMessageAsync(unitOfWork, item, $"Quality review — {outcome}: {note}", actorUserId, isAdmin);
            }

            var result = Mapper.Map<Entities.Support.SupportCaseDetail, DTOs.Support.SupportCaseDetail>(await GetDetailAsync(unitOfWork, caseId, actorUserId, isAdmin));

            await unitOfWork.Save();

            return result;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Support.SupportCaseDetail> AttachAsync(Guid caseId, Guid messageId, DTOs.Files.FileContent file, Guid actorUserId, bool isAdmin)
    {
        // Check the bytes and signature before opening the serializable unit of work. Store no public URL or client-supplied filename.
        var bytes = file.Content;
        var contentType = file.ContentType.Trim();
        Guard.ThrowIf<ValidationAppException>(bytes.Length == 0 || bytes.Length > SupportPolicy.MaximumFileBytes, SupportPolicy.InvalidAttachment);

        var extension = FileExtension(bytes, contentType);

        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var attachment = new Entities.Support.SupportAttachmentFile
            {
                Id = unitOfWork.GeneratePrimaryKey(),
                CaseId = caseId,
                MessageId = messageId,
                ContentType = contentType.ToLowerInvariant(),
                Bytes = bytes
            };
            attachment.FileName = "attachment-" + attachment.Id.ToString("N") + extension;

            var item = await EnsureCaseAsync(unitOfWork, caseId, actorUserId, isAdmin);
            Guard.ThrowIf<ConflictAppException>(item.Status != SupportPolicy.Open, SupportPolicy.CaseClosed);

            var message = (await support.MessagesAsync(unitOfWork, caseId)).SingleOrDefault(row => row.Id == messageId);
            Guard.ThrowIf<NotFoundAppException>(message?.AuthorUserId != actorUserId, AppErrorCodes.NotFound);

            var existing = await support.AttachmentsAsync(unitOfWork, caseId);
            Guard.ThrowIf<ValidationAppException>(existing.Count >= SupportPolicy.MaximumAttachments || existing.Sum(row => row.Size) + bytes.Length > SupportPolicy.MaximumCaseBytes, SupportPolicy.InvalidAttachment);

            await support.AttachmentCreateAsync(unitOfWork, attachment, actorUserId);

            var result = Mapper.Map<Entities.Support.SupportCaseDetail, DTOs.Support.SupportCaseDetail>(await GetDetailAsync(unitOfWork, caseId, actorUserId, isAdmin));

            await unitOfWork.Save();

            return result;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Files.FileContent> DownloadAsync(Guid caseId, Guid attachmentId, Guid actorUserId, bool isAdmin)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureCaseAsync(unitOfWork, caseId, actorUserId, isAdmin);

        var file = Guard.Found(await support.AttachmentGetAsync(unitOfWork, attachmentId));
        Guard.ThrowIf<NotFoundAppException>(file.CaseId != caseId, AppErrorCodes.NotFound);

        return Mapper.Map<Entities.Support.SupportAttachmentFile, DTOs.Files.FileContent>(file);
    }

    /// <summary>Loads a support case with its messages and attachments inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="caseId">The case to load.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <param name="isAdmin">Whether the actor is a platform administrator.</param>
    /// <returns>The case detail.</returns>
    private async Task<Entities.Support.SupportCaseDetail> GetDetailAsync(IUnitOfWork unitOfWork, Guid caseId, Guid actorUserId, bool isAdmin)
    {
        var item = await EnsureCaseAsync(unitOfWork, caseId, actorUserId, isAdmin);
        item.CanResolve = item.IssueType.HasValue && (isAdmin || item.ShopId.HasValue && await shops.CanManageAsync(unitOfWork, item.ShopId.Value, actorUserId));

        return new Entities.Support.SupportCaseDetail
        {
            Case = item,
            Messages = await support.MessagesAsync(unitOfWork, caseId),
            Attachments = await support.AttachmentsAsync(unitOfWork, caseId)
        };
    }

    /// <summary>Loads a case and requires that the actor is the customer, a shop manager or an administrator.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="caseId">The case to load.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <param name="isAdmin">Whether the actor is a platform administrator.</param>
    /// <returns>The support case.</returns>
    private async Task<Entities.Support.SupportCase> EnsureCaseAsync(IUnitOfWork unitOfWork, Guid caseId, Guid actorUserId, bool isAdmin)
    {
        var item = Guard.Found(await support.GetAsync(unitOfWork, caseId));
        if (isAdmin || item.CustomerUserId == actorUserId)
        {
            return item;
        }

        Guard.ThrowIfNot<NotFoundAppException>(item.ShopId.HasValue && await shops.CanManageAsync(unitOfWork, item.ShopId.Value, actorUserId), AppErrorCodes.NotFound);

        return item;
    }

    /// <summary>Adds a message to a case and queues the order notification inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="item">The case receiving the message.</param>
    /// <param name="body">The message text.</param>
    /// <param name="actorUserId">The author.</param>
    /// <param name="isAdmin">Whether the author is a platform administrator.</param>
    private async Task AddMessageAsync(IUnitOfWork unitOfWork, Entities.Support.SupportCase item, string body, Guid actorUserId, bool isAdmin)
    {
        Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(body) || body.Length > 2000, AppErrorCodes.Validation);

        var actor = Guard.ThrowIfNull<UnauthorizedAppException, Entities.Auth.UserAccount>(await users.GetByIdAsync(unitOfWork, actorUserId), AppErrorCodes.Unauthorized);

        await support.MessageCreateAsync(unitOfWork, new Entities.Support.SupportMessage
        {
            Id = unitOfWork.GeneratePrimaryKey(),
            CaseId = item.Id,
            AuthorUserId = actorUserId,
            AuthorName = actor.DisplayName,
            AuthorRole = actorUserId == item.CustomerUserId ? SupportPolicy.Customer : isAdmin ? SupportPolicy.PlatformTeam : SupportPolicy.ShopTeam,
            Body = body.Trim()
        });

        if (actorUserId != item.CustomerUserId)
        {
            await notifications.QueueAsync(unitOfWork, item.OrderId, OrderNotificationMessages.SupportTitle, OrderNotificationMessages.SupportBody, [item.OrderNumber, item.Subject], actorUserId);
        }
    }

    /// <summary>Resolves the file extension of an upload from its content type and signature.</summary>
    /// <param name="bytes">The uploaded bytes.</param>
    /// <param name="contentType">The declared content type.</param>
    /// <returns>The file extension including the dot.</returns>
    private static string FileExtension(byte[] bytes, string contentType)
    {
        var data = bytes.AsSpan();
        if (contentType.Equals("image/png", StringComparison.OrdinalIgnoreCase) && data.StartsWith(new byte[] { 0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a }))
        {
            return ".png";
        }

        if (contentType.Equals("image/jpeg", StringComparison.OrdinalIgnoreCase) && data.StartsWith(new byte[] { 0xff, 0xd8, 0xff }))
        {
            return ".jpg";
        }

        if (contentType.Equals(HttpResponsePolicy.PdfContentType, StringComparison.OrdinalIgnoreCase) && data.StartsWith("%PDF-"u8))
        {
            return ".pdf";
        }

        throw new ValidationAppException(SupportPolicy.InvalidAttachment);
    }
}
