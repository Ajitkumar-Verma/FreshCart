namespace FreshCart.Common.Responses.Get.Support;

/// <summary>Dedicated response contract for SupportMessage.</summary>
public sealed class SupportMessageResponse
{
    public Guid Id { get; set; }

    public Guid CaseId { get; set; }

    public Guid AuthorUserId { get; set; }

    public string AuthorName { get; set; } = string.Empty;

    public string AuthorRole { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }
}
