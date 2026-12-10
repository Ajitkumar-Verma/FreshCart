using FreshCart.Common.Constants;

namespace FreshCart.Common.Exceptions;
/// <summary>Represents invalid request data or a failed business validation rule.</summary>
public sealed class ValidationAppException(string errorCode = AppErrorCodes.Validation) : AppException(errorCode, 400);
