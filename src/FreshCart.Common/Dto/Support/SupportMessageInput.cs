namespace FreshCart.Common.Dto.Support;
public sealed class SupportMessageInput
{
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(2000, MinimumLength = 1)]
    public string Body { get; set; } = string.Empty;
}
