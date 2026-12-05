using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;

namespace FreshCart.Common.Validation;

public static class Guard
{
    public static string? OptionalTrimmed(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public static T NotNull<T>(T? value, string name) where T : class =>
        value ?? throw new ValidationAppException(AppErrorCodes.Validation);

    public static string NotNullOrWhiteSpace(string? value, string name) =>
        string.IsNullOrWhiteSpace(value) ? throw new ValidationAppException(AppErrorCodes.Validation) : value.Trim();

    public static int Positive(int value, string name) =>
        value > 0 ? value : throw new ValidationAppException(AppErrorCodes.Validation);

    public static decimal NonNegative(decimal value, string name) =>
        value >= 0 ? value : throw new ValidationAppException(AppErrorCodes.Validation);

    public static Guid NotEmpty(Guid value, string name) =>
        value != Guid.Empty ? value : throw new ValidationAppException(AppErrorCodes.Validation);

    public static void IsTrue(bool condition, string message)
    {
        if (!condition) throw new ValidationAppException(AppErrorCodes.Validation);
    }

    public static void IsFalse(bool condition, string message)
    {
        if (condition) throw new ValidationAppException(AppErrorCodes.Validation);
    }
}
