namespace FreshCart.Common.Requests.Delete.Shopping;

/// <summary>Route values accepted by ProductAlerts.Delete.</summary>
public sealed class DeleteProductAlertRequest
{
    public Guid VariantId { get; set; }
}
