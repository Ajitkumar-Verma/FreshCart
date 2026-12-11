using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using System.Data;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Auth;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Orders;
using FreshCart.IRepository.Support;
using FreshCart.IService.Notifications;
using FreshCart.IService.Support;

namespace FreshCart.Service.Support;
public sealed class SupportService(
    ISupportRepository support,
    IOrderRepository orders,
    IShopRepository shops,
    IUserRepository users,
    IOrderNotificationService notifications,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), ISupportService
{
    public async Task<IReadOnlyList<Entities.Support.SupportCase>> GetOrderAsync(Guid orderId, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        _ = await orders.GetByIdAsync(orderId, isAdmin ? null : actorUserId, cancellationToken) ?? throw new NotFoundAppException();

        return await support.ByOrderAsync(orderId, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Support.SupportCase>> GetShopAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();

        return await support.ByShopAsync(shopId, cancellationToken);
    }

    public async Task<Entities.Support.SupportCaseDetail> CreateAsync(Guid orderId, DTOs.Support.SupportCreateInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            _ = await orders.GetByIdAsync(orderId, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
            if (request.ShopOrderId.HasValue)
            {
                var shipment = await orders.GetShopOrderAsync(request.ShopOrderId.Value, cancellationToken) ?? throw new NotFoundAppException();
                if (shipment.OrderId != orderId)
                    throw new NotFoundAppException();
            }

            if (string.IsNullOrWhiteSpace(request.Subject) || request.Subject.Trim().Length < 3 || request.Subject.Length > 200)
                throw new ValidationAppException();
            var item = new Entities.Support.SupportCase
            {
                Id = UnitOfWork.GeneratePrimaryKey(),
                OrderId = orderId,
                ShopOrderId = request.ShopOrderId,
                Subject = request.Subject.Trim(),
                CustomerUserId = actorUserId
            };
            if (request.OrderItemId.HasValue || request.IssueType.HasValue || request.AffectedQuantity.HasValue)
            {
                if (!request.OrderItemId.HasValue || !request.IssueType.HasValue || !request.AffectedQuantity.HasValue || !request.ShopOrderId.HasValue || request.IssueType is < QualityIssuePolicy.Damaged or > QualityIssuePolicy.WrongItem)
                    throw new ValidationAppException();
                var shipment = await orders.GetShopOrderAsync(request.ShopOrderId.Value, cancellationToken) ?? throw new NotFoundAppException();
                if (shipment.Status != OrderStatuses.Delivered)
                    throw new ConflictAppException(AppErrorCodes.QualityReportInvalid);
                var line = (await orders.GetItemsByShopOrderIdAsync(shipment.Id, cancellationToken)).SingleOrDefault(line => line.Id == request.OrderItemId.Value) ?? throw new NotFoundAppException();

                var reported = (await support.ByOrderAsync(orderId, cancellationToken)).Where(report => report.OrderItemId == line.Id && report.Status == SupportPolicy.Open).Sum(report => report.AffectedQuantity ?? 0);
                var quantity = request.AffectedQuantity.Value;
                if (quantity <= 0 || quantity > line.Quantity - reported || decimal.Round(quantity, 3) != quantity)
                    throw new ConflictAppException(AppErrorCodes.QualityReportInvalid);
                item.OrderItemId = line.Id;
                item.IssueType = request.IssueType;
                item.AffectedQuantity = quantity;
                item.ProductName = line.ProductName;
                item.UnitName = line.UnitName;
            }

            await support.CreateAsync(item, actorUserId, cancellationToken);
            await AddMessageAsync(item, request.Message, actorUserId, false, cancellationToken);
            var result = await GetAsync(item.Id, actorUserId, false, cancellationToken);
            await UnitOfWork.Save(cancellationToken);

            return result;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<Entities.Support.SupportCaseDetail> GetAsync(Guid caseId, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var item = await EnsureCaseAsync(caseId, actorUserId, isAdmin, cancellationToken);
        item.CanResolve = item.IssueType.HasValue && (isAdmin || item.ShopId.HasValue && await shops.CanManageAsync(item.ShopId.Value, actorUserId, cancellationToken));

        return new Entities.Support.SupportCaseDetail
        {
            Case = item,
            Messages = await support.MessagesAsync(caseId, cancellationToken),
            Attachments = await support.AttachmentsAsync(caseId, cancellationToken)
        };
    }

    public async Task<Entities.Support.SupportCaseDetail> ReplyAsync(Guid caseId, DTOs.Support.SupportMessageInput request, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await MutateAsync(caseId, actorUserId, isAdmin, async item =>
        {
            if (item.Status != SupportPolicy.Open)
                throw new ConflictAppException(SupportPolicy.CaseClosed);
            await AddMessageAsync(item, request.Body, actorUserId, isAdmin, cancellationToken);
        }, cancellationToken);
    }

    public async Task<Entities.Support.SupportCaseDetail> SetStatusAsync(Guid caseId, byte status, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await MutateAsync(caseId, actorUserId, isAdmin, async item =>
        {
            if (status is not (SupportPolicy.Open or SupportPolicy.Closed))
                throw new ValidationAppException();
            if (item.Status == status)
                return;
            if (item.IssueType.HasValue && status == SupportPolicy.Closed && actorUserId != item.CustomerUserId)
                throw new ConflictAppException(AppErrorCodes.QualityReviewRequired);
            if (item.IssueType.HasValue && status == SupportPolicy.Open)
            {
                await support.ResolveQualityAsync(caseId, 0, null, status, actorUserId, cancellationToken);
                await AddMessageAsync(item, "Quality case reopened for further review.", actorUserId, isAdmin, cancellationToken);

                return;
            }

            await support.StatusAsync(caseId, status, actorUserId, cancellationToken);
            if (item.IssueType.HasValue)
                await AddMessageAsync(item, "Quality report closed by the customer.", actorUserId, isAdmin, cancellationToken);
        }, cancellationToken);
    }

    public async Task<Entities.Support.SupportCaseDetail> ResolveQualityAsync(Guid caseId, DTOs.Support.QualityResolutionInput request, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await MutateAsync(caseId, actorUserId, isAdmin, async item =>
        {
            if (!item.IssueType.HasValue)
                throw new ConflictAppException(SupportPolicy.CaseClosed);
            if (!isAdmin && (!item.ShopId.HasValue || !await shops.CanManageAsync(item.ShopId.Value, actorUserId, cancellationToken)))
                throw new ForbiddenAppException();
            if (request.Resolution is < QualityIssuePolicy.Resolved or > QualityIssuePolicy.Escalated || string.IsNullOrWhiteSpace(request.Note) || request.Note.Trim().Length < 5 || request.Note.Length > 1000)
                throw new ValidationAppException();
            if (item.Resolution == request.Resolution && item.ResolutionNote == request.Note.Trim())
                return;
            if (item.Status != SupportPolicy.Open)
                throw new ConflictAppException(SupportPolicy.CaseClosed);
            var status = request.Resolution == QualityIssuePolicy.Escalated ? SupportPolicy.Open : SupportPolicy.Closed;
            await support.ResolveQualityAsync(caseId, request.Resolution, request.Note.Trim(), status, actorUserId, cancellationToken);
            var outcome = request.Resolution switch
            {
                QualityIssuePolicy.Resolved => "Resolved",
                QualityIssuePolicy.Declined => "Declined",
                _ => "Escalated for further review"
            };
            await AddMessageAsync(item, $"Quality review — {outcome}: {request.Note.Trim()}", actorUserId, isAdmin, cancellationToken);
        }, cancellationToken);
    }

    public async Task<Entities.Support.SupportCaseDetail> AttachAsync(Guid caseId, Guid messageId, Stream content, string contentType, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        // Authorize before reading the upload. Store no public URL or executable filename.
        _ = await EnsureCaseAsync(caseId, actorUserId, isAdmin, cancellationToken);
        using var buffer = new MemoryStream();
        var chunk = new byte[81920];
        int count;
        while ((count = await content.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (buffer.Length + count > SupportPolicy.MaximumFileBytes)
                throw new ValidationAppException(SupportPolicy.InvalidAttachment);
            await buffer.WriteAsync(chunk.AsMemory(0, count), cancellationToken);
        }

        var bytes = buffer.ToArray();
        var extension = FileExtension(bytes, contentType);
        var attachment = new Entities.Support.SupportAttachmentFile
        {
            Id = UnitOfWork.GeneratePrimaryKey(),
            CaseId = caseId,
            MessageId = messageId,
            ContentType = contentType.ToLowerInvariant(),
            Bytes = bytes
        };
        attachment.FileName = "attachment-" + attachment.Id.ToString("N") + extension;

        return await MutateAsync(caseId, actorUserId, isAdmin, async item =>
        {
            if (item.Status != SupportPolicy.Open)
                throw new ConflictAppException(SupportPolicy.CaseClosed);
            var message = (await support.MessagesAsync(caseId, cancellationToken)).SingleOrDefault(row => row.Id == messageId);
            if (message?.AuthorUserId != actorUserId)
                throw new NotFoundAppException();
            var existing = await support.AttachmentsAsync(caseId, cancellationToken);
            if (existing.Count >= SupportPolicy.MaximumAttachments || existing.Sum(row => row.Size) + bytes.Length > SupportPolicy.MaximumCaseBytes)
                throw new ValidationAppException(SupportPolicy.InvalidAttachment);
            await support.AttachmentCreateAsync(attachment, actorUserId, cancellationToken);
        }, cancellationToken);
    }

    public async Task<Entities.Support.SupportAttachmentFile> DownloadAsync(Guid caseId, Guid attachmentId, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        _ = await EnsureCaseAsync(caseId, actorUserId, isAdmin, cancellationToken);
        var file = await support.AttachmentGetAsync(attachmentId, cancellationToken) ?? throw new NotFoundAppException();
        if (file.CaseId != caseId)
            throw new NotFoundAppException();

        return file;
    }

    private async Task<Entities.Support.SupportCase> EnsureCaseAsync(Guid caseId, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken)
    {
        var item = await support.GetAsync(caseId, cancellationToken) ?? throw new NotFoundAppException();
        if (isAdmin || item.CustomerUserId == actorUserId)
            return item;
        if (item.ShopId.HasValue && await shops.CanManageAsync(item.ShopId.Value, actorUserId, cancellationToken))
            return item;
        throw new NotFoundAppException();
    }

    private async Task<Entities.Support.SupportCaseDetail> MutateAsync(Guid caseId, Guid actorUserId, bool isAdmin, Func<Entities.Support.SupportCase, Task> operation, CancellationToken cancellationToken)
    {
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var item = await EnsureCaseAsync(caseId, actorUserId, isAdmin, cancellationToken);
            await operation(item);
            var result = await GetAsync(caseId, actorUserId, isAdmin, cancellationToken);
            await UnitOfWork.Save(cancellationToken);

            return result;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    private async Task AddMessageAsync(Entities.Support.SupportCase item, string body, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(body) || body.Length > 2000)
            throw new ValidationAppException();
        var actor = await users.GetByIdAsync(actorUserId, cancellationToken) ?? throw new UnauthorizedAppException();

        await support.MessageCreateAsync(new Entities.Support.SupportMessage
        {
            Id = UnitOfWork.GeneratePrimaryKey(),
            CaseId = item.Id,
            AuthorUserId = actorUserId,
            AuthorName = actor.DisplayName,
            AuthorRole = actorUserId == item.CustomerUserId ? SupportPolicy.Customer : isAdmin ? SupportPolicy.PlatformTeam : SupportPolicy.ShopTeam,
            Body = body.Trim()
        }, cancellationToken);
        if (actorUserId != item.CustomerUserId)
            await notifications.QueueAsync(item.OrderId, OrderNotificationMessages.SupportTitle, OrderNotificationMessages.SupportBody, [item.OrderNumber, item.Subject], actorUserId, cancellationToken);
    }

    private static string FileExtension(byte[] bytes, string contentType)
    {
        var data = bytes.AsSpan();
        if (contentType.Equals("image/png", StringComparison.OrdinalIgnoreCase) && data.StartsWith(new byte[] { 0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a }))
            return ".png";
        if (contentType.Equals("image/jpeg", StringComparison.OrdinalIgnoreCase) && data.StartsWith(new byte[] { 0xff, 0xd8, 0xff }))
            return ".jpg";
        if (contentType.Equals(HttpResponsePolicy.PdfContentType, StringComparison.OrdinalIgnoreCase) && data.StartsWith("%PDF-"u8))
            return ".pdf";
        throw new ValidationAppException(SupportPolicy.InvalidAttachment);
    }
}
