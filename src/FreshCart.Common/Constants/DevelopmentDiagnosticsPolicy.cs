namespace FreshCart.Common.Constants;

public static class DevelopmentDiagnosticsPolicy
{
    public const string DirectoryKey = "DevelopmentDiagnostics:Directory";
    public const string DefaultDirectory = "App_Data/Diagnostics";
    public const string FileName = "errors.jsonl";
    public const long MaximumFileBytes = 1024 * 1024;
}
