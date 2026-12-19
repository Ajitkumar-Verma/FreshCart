using FreshCart.Common.Persistence;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Auth;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Auth;
using FreshCart.IService.Auth;

namespace FreshCart.Service.Auth;
public sealed class ProfilePictureService(ICoreServices coreServices, IUserRepository users) : ServiceBase(coreServices), IProfilePictureService
{
    public async Task<DTOs.Auth.ProfilePicture> GetAsync(Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<Entities.Auth.ProfilePicture, DTOs.Auth.ProfilePicture>(Guard.Found(await users.GetProfilePictureAsync(unitOfWork, userId)));
    }

    public async Task SetAsync(Guid userId, Stream content, string contentType)
    {
        Guard.ThrowIf<ValidationAppException>(contentType != ProfilePicturePolicy.Jpeg && contentType != ProfilePicturePolicy.Png, AppErrorCodes.ProfilePictureInvalid);

        using var output = new MemoryStream();
        var buffer = new byte[81920];
        int count;
        while ((count = await content.ReadAsync(buffer)) > 0)
        {
            Guard.ThrowIf<ValidationAppException>(output.Length + count > ProfilePicturePolicy.MaximumBytes, AppErrorCodes.ProfilePictureInvalid);

            await output.WriteAsync(buffer.AsMemory(0, count));
        }

        var bytes = output.ToArray();
        var valid = contentType == ProfilePicturePolicy.Png ? bytes.Length >= 24 && bytes.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }) : bytes.Length >= 4 && bytes[0] == 255 && bytes[1] == 216 && bytes[2] == 255 && bytes[^2] == 255 && bytes[^1] == 217;
        Guard.ThrowIfNot<ValidationAppException>(valid, AppErrorCodes.ProfilePictureInvalid);

        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            Guard.ThrowIfNot<NotFoundAppException>(await users.SetProfilePictureAsync(unitOfWork, userId, bytes, contentType), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task RemoveAsync(Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        try
        {
            Guard.ThrowIfNot<NotFoundAppException>(await users.SetProfilePictureAsync(unitOfWork, userId, null, null), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }
}
