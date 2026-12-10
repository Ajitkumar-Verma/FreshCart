namespace FreshCart.Common.Requests.Post.Support;

/// <summary>Dedicated input contract for SupportCreateRequest.</summary>
public sealed class CreateSupportCreateRequest
{
    public Guid? OrderItemId { get; set; }

    [System.ComponentModel.DataAnnotations.Range(1, 4)]
    public byte? IssueType { get; set; }

    [System.ComponentModel.DataAnnotations.Range(typeof(decimal), "0.001", "9999999")]
    public decimal? AffectedQuantity { get; set; }

    public Guid? ShopOrderId { get; set; }

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(200, MinimumLength = 3)]
    public string Subject { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(2000, MinimumLength = 5)]
    public string Message { get; set; } = string.Empty;
}
