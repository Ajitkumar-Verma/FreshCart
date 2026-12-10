namespace FreshCart.Common.Requests.Post.Support;

/// <summary>Dedicated input contract for SupportMessageRequest.</summary>
public sealed class ReplySupportMessageRequest
{
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(2000, MinimumLength = 1)]
    public string Body { get; set; } = string.Empty;
}
