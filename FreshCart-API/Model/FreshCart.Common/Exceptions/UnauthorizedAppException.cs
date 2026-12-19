using FreshCart.Common.Constants;

namespace FreshCart.Common.Exceptions;
/// <summary>Represents a request without valid authentication.</summary>
public sealed class UnauthorizedAppException(string errorCode = AppErrorCodes.Unauthorized) : AppException(errorCode, 401);
