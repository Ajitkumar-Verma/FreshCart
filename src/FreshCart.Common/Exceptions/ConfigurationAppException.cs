using FreshCart.Common.Constants;

namespace FreshCart.Common.Exceptions;
/// <summary>Represents a required server-side application configuration that is missing.</summary>
public sealed class ConfigurationAppException(string errorCode = AppErrorCodes.InternalError) : AppException(errorCode, 500);
