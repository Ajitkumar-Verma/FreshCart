using Microsoft.Extensions.Configuration;
using FreshCart.Common.Persistence;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Configuration;
using FreshCart.Common.Exceptions;
using FreshCart.IService.Catalog;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;

namespace FreshCart.Service.Catalog;
public sealed class LocalProductImageStorage(
    IWebHostEnvironment environment,
    IOptions<ImageStorageOptions> options,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IProductImageStorage
{
    private static readonly IReadOnlyDictionary<string, (string Extension, byte[] Signature)> Types = new Dictionary<string, (string, byte[])>(StringComparer.OrdinalIgnoreCase)
    {
        ["image/jpeg"] = (".jpg", [0xFF, 0xD8, 0xFF]),
        ["image/png"] = (".png", [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]),
        ["image/gif"] = (".gif", [0x47, 0x49, 0x46, 0x38]),
        ["image/webp"] = (".webp", [0x52, 0x49, 0x46, 0x46])
    };
    private readonly string root = Path.GetFullPath(Path.IsPathRooted(options.Value.Directory) ? options.Value.Directory : Path.Combine(environment.ContentRootPath, options.Value.Directory));
    private readonly long maximumBytes = Math.Clamp(options.Value.MaximumBytes, 1, 20 * 1024 * 1024);
    public async Task<DTOs.Catalog.StoredProductImage> StoreAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (!Types.TryGetValue(contentType, out var type) || content.CanSeek && (content.Length == 0 || content.Length > maximumBytes))
            throw new ValidationAppException();
        var id = UnitOfWork.GeneratePrimaryKey().ToString("N");
        var path = Path.Combine(root, id + type.Extension);
        Directory.CreateDirectory(root);
        try
        {
            await using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous))
            {
                var header = new byte[12];
                var read = await content.ReadAsync(header.AsMemory(0, header.Length), cancellationToken);
                var validHeader = read >= type.Signature.Length && header.AsSpan(0, type.Signature.Length).SequenceEqual(type.Signature) && (!contentType.Equals("image/webp", StringComparison.OrdinalIgnoreCase) || read >= 12 && header.AsSpan(8, 4).SequenceEqual("WEBP"u8));
                if (!validHeader)
                    throw new ValidationAppException();
                await output.WriteAsync(header.AsMemory(0, read), cancellationToken);
                var buffer = new byte[81920];
                long total = read;
                int count;
                while ((count = await content.ReadAsync(buffer, cancellationToken)) > 0)
                {
                    total += count;
                    if (total > maximumBytes)
                        throw new ValidationAppException();
                    await output.WriteAsync(buffer.AsMemory(0, count), cancellationToken);
                }
            }
        }
        catch
        {
            if (File.Exists(path))
                File.Delete(path);
            throw;
        }

        return new DTOs.Catalog.StoredProductImage
        {
            Url = $"/uploads/{Path.GetFileName(path)}",
            PhysicalPath = path
        };
    }

    public async Task DeleteAsync(string url, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (Uri.TryCreate(url, UriKind.Relative, out _) && url.StartsWith("/uploads/", StringComparison.Ordinal))
        {
            var fileName = Path.GetFileName(url);
            var path = Path.Combine(root, fileName);
            if (File.Exists(path))
                File.Delete(path);
        }

        return;
    }
}
