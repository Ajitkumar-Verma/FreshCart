using System.Security.Cryptography;

namespace FreshCart.Common.Persistence;

/// <summary>
/// Creates sequential, SQL Server friendly primary-key GUIDs (comb style): ten random bytes followed by a six-byte
/// big-endian millisecond timestamp. SQL Server compares a <c>uniqueidentifier</c> by its last six bytes first, so keys
/// created later sort later and inserts append to the index instead of splitting pages like random GUIDs. Time never
/// goes backwards inside one process. <see cref="Guid.CreateVersion7()"/> is not used: it puts the time in the first bytes,
/// which SQL Server orders last.
/// </summary>
/// <param name="clock">The clock the timestamp comes from.</param>
public sealed class GuidIdGenerator(TimeProvider clock) : IIdGenerator
{
    private const int RandomBytes = 10;
    private const int TimestampBytes = 6;

    private readonly object _gate = new();
    private long _lastTimestamp;

    /// <summary>Generates a fresh, increasing primary key without accessing the database.</summary>
    /// <returns>A new sequential GUID.</returns>
    public Guid GeneratePrimaryKey()
    {
        Span<byte> bytes = stackalloc byte[RandomBytes + TimestampBytes];
        RandomNumberGenerator.Fill(bytes[..RandomBytes]);
        long timestamp;
        lock (_gate)
        {
            timestamp = Math.Max(clock.GetUtcNow().ToUnixTimeMilliseconds(), _lastTimestamp + 1);
            _lastTimestamp = timestamp;
        }

        for (var index = TimestampBytes - 1; index >= 0; index--)
        {
            bytes[RandomBytes + index] = (byte)(timestamp & 0xFF);
            timestamp >>= 8;
        }

        return new Guid(bytes);
    }
}
