using Microsoft.Extensions.Configuration;
using FreshCart.Common.Persistence;
using FreshCart.Service.Common;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Auth;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.IRepository.Auth;
using FreshCart.IService.Auth;

namespace FreshCart.Service.Auth;
public sealed class ProfilePictureService(
    IUserRepository users,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IProfilePictureService
{
    public async Task<Entities.Auth.ProfilePicture> GetAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await users.GetProfilePictureAsync(userId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task SetAsync(Guid userId, Stream content, string contentType, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (contentType != ProfilePicturePolicy.Jpeg && contentType != ProfilePicturePolicy.Png)
            throw new ValidationAppException(AppErrorCodes.ProfilePictureInvalid);
        using var output = new MemoryStream();
        var buffer = new byte[81920];
        int count;
        while ((count = await content.ReadAsync(buffer, cancellationToken)) > 0)
        {
            if (output.Length + count > ProfilePicturePolicy.MaximumBytes)
                throw new ValidationAppException(AppErrorCodes.ProfilePictureInvalid);
            await output.WriteAsync(buffer.AsMemory(0, count), cancellationToken);
        }

        var bytes = output.ToArray();
        var valid = contentType == ProfilePicturePolicy.Png ? bytes.Length >= 24 && bytes.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }) : bytes.Length >= 4 && bytes[0] == 255 && bytes[1] == 216 && bytes[2] == 255 && bytes[^2] == 255 && bytes[^1] == 217;
        if (!valid)
            throw new ValidationAppException(AppErrorCodes.ProfilePictureInvalid);
        if (!await users.SetProfilePictureAsync(userId, bytes, contentType, cancellationToken))
            throw new NotFoundAppException();
    }

    public async Task RemoveAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (!await users.SetProfilePictureAsync(userId, null, null, cancellationToken))
            throw new NotFoundAppException();
    }
}
