using System.Data;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.Common.Support;
using FreshCart.IRepository.Auth;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Orders;
using FreshCart.IRepository.Support;
using FreshCart.IService.Notifications;
using FreshCart.IService.Support;

namespace FreshCart.Service.Support;

public sealed class SupportService(ISupportRepository support, IOrderRepository orders, IShopRepository shops,
    IUserRepository users, IOrderNotificationService notifications, IUnitOfWork unitOfWork, IIdGenerator ids) : ISupportService
{
    public async Task<IReadOnlyList<SupportCase>> GetOrderAsync(Guid orderId, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        _ = await orders.GetByIdAsync(orderId, isAdmin ? null : actorUserId, cancellationToken) ?? throw new NotFoundAppException();
        return await support.ByOrderAsync(orderId, cancellationToken);
    }

    public async Task<IReadOnlyList<SupportCase>> GetShopAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken)) throw new ForbiddenAppException();
        return await support.ByShopAsync(shopId, cancellationToken);
    }

    public async Task<SupportCaseDetail> CreateAsync(Guid orderId, SupportCreateRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            _ = await orders.GetByIdAsync(orderId, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
            if (request.ShopOrderId.HasValue)
            {
                var shipment = await orders.GetShopOrderAsync(request.ShopOrderId.Value, cancellationToken) ?? throw new NotFoundAppException();
                if (shipment.OrderId != orderId) throw new NotFoundAppException();
            }
            if (string.IsNullOrWhiteSpace(request.Subject) || request.Subject.Trim().Length < 3 || request.Subject.Length > 200)
                throw new ValidationAppException();
            var item = new SupportCase { Id = ids.NewId(), OrderId = orderId, ShopOrderId = request.ShopOrderId, Subject = request.Subject.Trim(), CustomerUserId = actorUserId };
            await support.CreateAsync(item, actorUserId, cancellationToken);
            await AddMessageAsync(item, request.Message, actorUserId, false, cancellationToken);
            var result = await GetAsync(item.Id, actorUserId, false, cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);
            return result;
        }
        catch { await unitOfWork.RollbackAsync(CancellationToken.None); throw; }
    }

    public async Task<SupportCaseDetail> GetAsync(Guid caseId, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var item = await EnsureCaseAsync(caseId, actorUserId, isAdmin, cancellationToken);
        return new SupportCaseDetail { Case = item, Messages = await support.MessagesAsync(caseId, cancellationToken), Attachments = await support.AttachmentsAsync(caseId, cancellationToken) };
    }

    public Task<SupportCaseDetail> ReplyAsync(Guid caseId, SupportMessageRequest request, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default)
        => MutateAsync(caseId, actorUserId, isAdmin, async item =>
        {
            if (item.Status != SupportPolicy.Open) throw new ConflictAppException(SupportPolicy.CaseClosed);
            await AddMessageAsync(item, request.Body, actorUserId, isAdmin, cancellationToken);
        }, cancellationToken);

    public Task<SupportCaseDetail> SetStatusAsync(Guid caseId, byte status, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default)
        => MutateAsync(caseId, actorUserId, isAdmin, async item =>
        {
            if (status is not (SupportPolicy.Open or SupportPolicy.Closed)) throw new ValidationAppException();
            if (item.Status == status) return;
            await support.StatusAsync(caseId, status, actorUserId, cancellationToken);
        }, cancellationToken);

    public async Task<SupportCaseDetail> AttachAsync(Guid caseId, Guid messageId, Stream content, string contentType, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        // Authorize before reading the upload. Store no public URL or executable filename.
        _ = await EnsureCaseAsync(caseId, actorUserId, isAdmin, cancellationToken);
        using var buffer = new MemoryStream();
        var chunk = new byte[81920];
        int count;
        while ((count = await content.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (buffer.Length + count > SupportPolicy.MaximumFileBytes) throw new ValidationAppException(SupportPolicy.InvalidAttachment);
            await buffer.WriteAsync(chunk.AsMemory(0, count), cancellationToken);
        }
        var bytes = buffer.ToArray();
        var extension = FileExtension(bytes, contentType);
        var attachment = new SupportAttachmentFile { Id = ids.NewId(), CaseId = caseId, MessageId = messageId, ContentType = contentType.ToLowerInvariant(), Bytes = bytes };
        attachment.FileName = "attachment-" + attachment.Id.ToString("N") + extension;
        return await MutateAsync(caseId, actorUserId, isAdmin, async item =>
        {
            if (item.Status != SupportPolicy.Open) throw new ConflictAppException(SupportPolicy.CaseClosed);
            var message = (await support.MessagesAsync(caseId, cancellationToken)).SingleOrDefault(row => row.Id == messageId);
            if (message?.AuthorUserId != actorUserId) throw new NotFoundAppException();
            var existing = await support.AttachmentsAsync(caseId, cancellationToken);
            if (existing.Count >= SupportPolicy.MaximumAttachments || existing.Sum(row => row.Size) + bytes.Length > SupportPolicy.MaximumCaseBytes)
                throw new ValidationAppException(SupportPolicy.InvalidAttachment);
            await support.AttachmentCreateAsync(attachment, actorUserId, cancellationToken);
        }, cancellationToken);
    }

    public async Task<SupportAttachmentFile> DownloadAsync(Guid caseId, Guid attachmentId, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        _ = await EnsureCaseAsync(caseId, actorUserId, isAdmin, cancellationToken);
        var file = await support.AttachmentGetAsync(attachmentId, cancellationToken) ?? throw new NotFoundAppException();
        if (file.CaseId != caseId) throw new NotFoundAppException();
        return file;
    }

    private async Task<SupportCase> EnsureCaseAsync(Guid caseId, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken)
    {
        var item = await support.GetAsync(caseId, cancellationToken) ?? throw new NotFoundAppException();
        if (isAdmin || item.CustomerUserId == actorUserId) return item;
        if (item.ShopId.HasValue && await shops.CanManageAsync(item.ShopId.Value, actorUserId, cancellationToken)) return item;
        throw new NotFoundAppException();
    }

    private async Task<SupportCaseDetail> MutateAsync(Guid caseId, Guid actorUserId, bool isAdmin, Func<SupportCase, Task> operation, CancellationToken cancellationToken)
    {
        await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var item = await EnsureCaseAsync(caseId, actorUserId, isAdmin, cancellationToken);
            await operation(item);
            var result = await GetAsync(caseId, actorUserId, isAdmin, cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);
            return result;
        }
        catch { await unitOfWork.RollbackAsync(CancellationToken.None); throw; }
    }

    private async Task AddMessageAsync(SupportCase item, string body, Guid actorUserId, bool isAdmin, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(body) || body.Length > 2000) throw new ValidationAppException();
        var actor = await users.GetByIdAsync(actorUserId, cancellationToken) ?? throw new UnauthorizedAppException();
        await support.MessageCreateAsync(new SupportMessage
        {
            Id = ids.NewId(), CaseId = item.Id, AuthorUserId = actorUserId, AuthorName = actor.DisplayName,
            AuthorRole = actorUserId == item.CustomerUserId ? SupportPolicy.Customer : isAdmin ? SupportPolicy.PlatformTeam : SupportPolicy.ShopTeam,
            Body = body.Trim()
        }, cancellationToken);
        if (actorUserId != item.CustomerUserId)
            await notifications.QueueAsync(item.OrderId, OrderNotificationMessages.SupportTitle, OrderNotificationMessages.SupportBody, [item.OrderNumber, item.Subject], actorUserId, cancellationToken);
    }

    private static string FileExtension(byte[] bytes, string contentType)
    {
        var data = bytes.AsSpan();
        if (contentType.Equals("image/png", StringComparison.OrdinalIgnoreCase) && data.StartsWith(new byte[] { 0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a })) return ".png";
        if (contentType.Equals("image/jpeg", StringComparison.OrdinalIgnoreCase) && data.StartsWith(new byte[] { 0xff, 0xd8, 0xff })) return ".jpg";
        if (contentType.Equals(HttpResponsePolicy.PdfContentType, StringComparison.OrdinalIgnoreCase) && data.StartsWith("%PDF-"u8)) return ".pdf";
        throw new ValidationAppException(SupportPolicy.InvalidAttachment);
    }
}
