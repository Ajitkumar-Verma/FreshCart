namespace FreshCart.Common.Support;

public sealed class SupportCreateRequest
{
    public Guid? ShopOrderId { get; set; }

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(200, MinimumLength = 3)]
    public string Subject { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(2000, MinimumLength = 5)]
    public string Message { get; set; } = string.Empty;
}
