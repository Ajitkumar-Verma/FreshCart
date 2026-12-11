using System.Text;
using System.Text.Json;
using FreshCart.Common.Constants;

namespace FreshCart.Api.Logging;
internal sealed class DevelopmentErrorLoggerProviderErrorLogger(string category, Action<DevelopmentErrorLoggerProviderErrorEntry> write) : ILogger
{
    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull
    {
        return null;
    }

    public bool IsEnabled(LogLevel logLevel)
    {
        return logLevel is LogLevel.Error or LogLevel.Critical;
    }

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel))
            return;
        write(new DevelopmentErrorLoggerProviderErrorEntry { TimestampUtc = DateTime.UtcNow, Category = category, Message = formatter(state, exception), Exception = exception?.ToString() });
    }
}
