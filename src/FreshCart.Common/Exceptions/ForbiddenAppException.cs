using FreshCart.Common.Constants;

namespace FreshCart.Common.Exceptions;
/// <summary>Represents an authenticated caller who lacks required permission.</summary>
public sealed class ForbiddenAppException(string errorCode = AppErrorCodes.Forbidden) : AppException(errorCode, 403);
