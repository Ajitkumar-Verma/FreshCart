using System.Text;
using System.Text.Json;
using FreshCart.Common.Constants;

namespace FreshCart.Api.Logging;
/// <summary>Keeps bounded local development error details outside public static-file directories.</summary>
public sealed class DevelopmentErrorLoggerProvider(string directory) : ILoggerProvider
{
    private readonly object gate = new();
    private readonly string filePath = Path.Combine(Path.GetFullPath(directory), DevelopmentDiagnosticsPolicy.FileName);
    public ILogger CreateLogger(string categoryName)
    {
        return new DevelopmentErrorLoggerProviderErrorLogger(categoryName, Write);
    }

    public void Dispose()
    {
    }

    private void Write(DevelopmentErrorLoggerProviderErrorEntry entry)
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
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
