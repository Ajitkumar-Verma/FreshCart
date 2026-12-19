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

    public static void IsTrue(bool condition, string errorCode)
    {
        if (!condition)
            throw new ValidationAppException(errorCode);
    }

    public static void IsFalse(bool condition, string errorCode)
    {
        if (condition)
            throw new ValidationAppException(errorCode);
    }

    /// <summary>Throws <typeparamref name="TException"/> with <paramref name="errorCode"/> when <paramref name="condition"/> is true.</summary>
    /// <typeparam name="TException">The application exception to throw.</typeparam>
    /// <param name="condition">The business rule violation to test; pass the real condition.</param>
    /// <param name="errorCode">The <see cref="AppErrorCodes"/> value returned to the client.</param>
    public static void ThrowIf<TException>(bool condition, string errorCode)
        where TException : AppException
    {
        if (condition)
        {
            throw Create<TException>(errorCode);
        }
    }

    /// <summary>Throws <typeparamref name="TException"/> with <paramref name="errorCode"/> when <paramref name="condition"/> is false.</summary>
    /// <typeparam name="TException">The application exception to throw.</typeparam>
    /// <param name="condition">The business rule that must hold.</param>
    /// <param name="errorCode">The <see cref="AppErrorCodes"/> value returned to the client.</param>
    public static void ThrowIfNot<TException>(bool condition, string errorCode)
        where TException : AppException
    {
        if (!condition)
        {
            throw Create<TException>(errorCode);
        }
    }

    /// <summary>Returns <paramref name="value"/>, or throws <typeparamref name="TException"/> with <paramref name="errorCode"/> when it is null.</summary>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <typeparam name="TException">The application exception to throw.</typeparam>
    /// <param name="value">The value that must exist.</param>
    /// <param name="errorCode">The <see cref="AppErrorCodes"/> value returned to the client.</param>
    /// <returns>The non-null value.</returns>
    public static TValue ThrowIfNull<TException, TValue>(TValue? value, string errorCode)
        where TException : AppException
        where TValue : class
    {
        return value ?? throw Create<TException>(errorCode);
    }

    private static TException Create<TException>(string errorCode)
        where TException : AppException
    {
        return (TException)Activator.CreateInstance(typeof(TException), errorCode)!;
    }
}
