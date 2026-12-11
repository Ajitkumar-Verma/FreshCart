using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;

namespace FreshCart.Common.Validation;
public static class Guard
{
    /// <summary>Requires an existing persisted entity.</summary>
    /// <typeparam name="T">Entity type.</typeparam>
    /// <param name="value">Fetched entity.</param>
    /// <returns>The existing entity.</returns>
    /// <exception cref="NotFoundAppException">The entity does not exist.</exception>
    public static T Found<T>(T? value)
        where T : class
    {
        if (value is null)
        {
            throw new NotFoundAppException();
        }

        return value;
    }

    public static string? OptionalTrimmed(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public static T NotNull<T>(T? value, string name)
        where T : class
    {
        return value ?? throw new ValidationAppException(AppErrorCodes.Validation);
    }

    public static string NotNullOrWhiteSpace(string? value, string name)
    {
        return string.IsNullOrWhiteSpace(value) ? throw new ValidationAppException(AppErrorCodes.Validation) : value.Trim();
    }

    public static int Positive(int value, string name)
    {
        return value > 0 ? value : throw new ValidationAppException(AppErrorCodes.Validation);
    }

    public static decimal NonNegative(decimal value, string name)
    {
        return value >= 0 ? value : throw new ValidationAppException(AppErrorCodes.Validation);
    }

    public static Guid NotEmpty(Guid value, string name)
    {
        return value != Guid.Empty ? value : throw new ValidationAppException(AppErrorCodes.Validation);
    }

    public static void IsTrue(bool condition, string message)
    {
        if (!condition)
            throw new ValidationAppException(AppErrorCodes.Validation);
    }

    public static void IsFalse(bool condition, string message)
    {
        if (condition)
            throw new ValidationAppException(AppErrorCodes.Validation);
    }
}
