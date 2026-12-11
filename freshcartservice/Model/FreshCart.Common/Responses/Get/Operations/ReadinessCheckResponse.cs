namespace FreshCart.Common.Responses.Get.Operations;

/// <summary>Dedicated response contract for ReadinessCheck.</summary>
public sealed class ReadinessCheckResponse
{
    public string Key { get; set; } = string.Empty;

    public bool Ready { get; set; }

    public bool Required { get; set; }
}
