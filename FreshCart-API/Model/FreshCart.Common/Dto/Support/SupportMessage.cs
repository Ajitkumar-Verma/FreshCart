namespace FreshCart.Common.Dto.Support;

/// <summary>Dedicated dto contract for SupportMessage.</summary>
public sealed class SupportMessage
{
    public Guid Id { get; set; }

    public Guid CaseId { get; set; }

    public Guid AuthorUserId { get; set; }

    public string AuthorName { get; set; } = string.Empty;

    public string AuthorRole { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }
}
