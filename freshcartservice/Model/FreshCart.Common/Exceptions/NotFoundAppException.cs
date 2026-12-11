using FreshCart.Common.Constants;

namespace FreshCart.Common.Exceptions;
/// <summary>Represents a requested resource that does not exist or is unavailable.</summary>
public sealed class NotFoundAppException(string errorCode = AppErrorCodes.NotFound) : AppException(errorCode, 404);
