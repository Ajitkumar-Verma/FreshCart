namespace FreshCart.Common.Contracts;

/// <summary>Returns localized validation messages for individual request fields.</summary>
public sealed class ValidationApiResponse : ApiResponse<object?>
{
    /// <summary>Creates a validation failure response.</summary>
    /// <param name="status">The HTTP status.</param>
    /// <param name="code">The application error code.</param>
    /// <param name="message">The localized summary.</param>
    /// <param name="traceId">The request trace identifier.</param>
    /// <param name="path">The request path.</param>
    /// <param name="errors">Localized messages keyed by request field.</param>
    public ValidationApiResponse(
        int status,
        string code,
        string message,
        string? traceId,
        string? path,
        IReadOnlyDictionary<string, string[]> errors)
        : base(status, false, code, message, null, traceId, path)
    {
        Errors = errors;
    }

    /// <summary>Localized messages keyed by request field.</summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; set; }
}