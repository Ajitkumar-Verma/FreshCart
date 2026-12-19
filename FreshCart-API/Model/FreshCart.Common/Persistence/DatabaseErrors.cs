using System.Data.Common;

namespace FreshCart.Common.Persistence;

/// <summary>Classifies database failures so a caller can decide whether repeating the whole unit of work is safe.</summary>
public static class DatabaseErrors
{
    /// <summary>SQL Server error number reported to the transaction chosen as the deadlock victim.</summary>
    private const int DeadlockVictimNumber = 1205;

    /// <summary>
    /// Tells whether the exception, or one it wraps, is SQL Server choosing the transaction as a deadlock victim. The
    /// whole transaction has been rolled back by the server, so repeating it from the start is safe while nothing outside
    /// the database has been done.
    /// </summary>
    /// <param name="exception">The failure to inspect.</param>
    /// <returns><c>true</c> when the failure is a deadlock victim error.</returns>
    public static bool IsDeadlockVictim(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is DbException dbException && ErrorNumber(dbException) == DeadlockVictimNumber)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Reads the provider error number (<c>SqlException.Number</c>); <see cref="DbException"/> does not expose it.</summary>
    private static int? ErrorNumber(DbException exception)
    {
        return exception.GetType().GetProperty("Number")?.GetValue(exception) as int?;
    }
}
