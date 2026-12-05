using System.Text;
using System.Text.Json;
using FreshCart.Common.Constants;

namespace FreshCart.Api.Logging;

/// <summary>Keeps bounded local development error details outside public static-file directories.</summary>
public sealed class DevelopmentErrorLoggerProvider(string directory) : ILoggerProvider
{
    private readonly object gate = new();
    private readonly string filePath = Path.Combine(Path.GetFullPath(directory), DevelopmentDiagnosticsPolicy.FileName);

    public ILogger CreateLogger(string categoryName) => new ErrorLogger(categoryName, Write);

    public void Dispose() { }

    private void Write(ErrorEntry entry)
    {
        try
        {
            lock (gate)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
                if (File.Exists(filePath) && new FileInfo(filePath).Length >= DevelopmentDiagnosticsPolicy.MaximumFileBytes)
                    File.Move(filePath, filePath + ".previous", true);
                File.AppendAllText(filePath, JsonSerializer.Serialize(entry) + Environment.NewLine, new UTF8Encoding(false));
            }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private sealed class ErrorLogger(string category, Action<ErrorEntry> write) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel is LogLevel.Error or LogLevel.Critical;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel)) return;
            write(new ErrorEntry
            {
                TimestampUtc = DateTime.UtcNow,
                Category = category,
                Message = formatter(state, exception),
                Exception = exception?.ToString()
            });
        }
    }

    private sealed class ErrorEntry
    {
        public DateTime TimestampUtc { get; set; }

        public string Category { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string? Exception { get; set; }
    }
}
