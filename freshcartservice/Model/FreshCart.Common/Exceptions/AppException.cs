using FreshCart.Common.Constants;

namespace FreshCart.Common.Exceptions;
/// <summary>Base type for application errors that can safely be returned to API clients.</summary>
public abstract class AppException : Exception
{
    protected AppException(string errorCode, int statusCode, Exception? innerException = null) : base(errorCode, innerException)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }

    public string ErrorCode { get; }

    public int StatusCode { get; }
}
