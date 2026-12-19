using FreshCart.Common.Constants;

namespace FreshCart.Common.Exceptions;
/// <summary>Represents a conflict with the current state of a resource.</summary>
public sealed class ConflictAppException(string errorCode = AppErrorCodes.Conflict) : AppException(errorCode, 409);
