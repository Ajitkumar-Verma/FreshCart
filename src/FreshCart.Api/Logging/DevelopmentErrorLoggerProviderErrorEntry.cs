using System.Text;
using System.Text.Json;
using FreshCart.Common.Constants;

namespace FreshCart.Api.Logging;
internal sealed class DevelopmentErrorLoggerProviderErrorEntry
{
    public DateTime TimestampUtc { get; set; }

    public string Category { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string? Exception { get; set; }
}
