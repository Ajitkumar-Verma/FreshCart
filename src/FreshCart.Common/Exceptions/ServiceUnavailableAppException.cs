using FreshCart.Common.Constants;

namespace FreshCart.Common.Exceptions;
/// <summary>Represents a service that is not ready to accept requests.</summary>
public sealed class ServiceUnavailableAppException(string errorCode = AppErrorCodes.ApplicationNotReady) : AppException(errorCode, 503);
