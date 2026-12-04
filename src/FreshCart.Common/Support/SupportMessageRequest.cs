namespace FreshCart.Common.Support;

public sealed class SupportMessageRequest
{
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(2000, MinimumLength = 1)]
    public string Body { get; set; } = string.Empty;
}
