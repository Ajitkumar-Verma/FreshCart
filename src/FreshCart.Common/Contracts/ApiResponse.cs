namespace FreshCart.Common.Contracts;

/// <summary>Consistent API response envelope for successful results and errors.</summary>
public sealed class ApiResponse<T>
{
    public ApiResponse(
        int status,
        bool success,
        string? code,
        string message,
        T? data,
        string? traceId,
        string? path)
    {
        Status = status;
        Success = success;
        Code = code;
        Message = message;
        Data = data;
        TraceId = traceId;
        Path = path;
    }

    public int Status { get; set; }

    public bool Success { get; set; }

    public string? Code { get; set; }

    public string Message { get; set; }

    public T? Data { get; set; }

    public string? TraceId { get; set; }

    public string? Path { get; set; }
}
