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
    public async Task<DTOs.Files.FileContent> GetAsync(Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var file = Mapper.Map<Entities.Auth.ProfilePicture, DTOs.Files.FileContent>(Guard.Found(await users.GetProfilePictureAsync(unitOfWork, userId)));
        file.FileName = file.ContentType == ProfilePicturePolicy.Png ? ProfilePicturePolicy.PngFileName : ProfilePicturePolicy.JpegFileName;

        return file;
    }

    public async Task SetAsync(Guid userId, DTOs.Files.FileContent file)
    {
        var contentType = file.ContentType.Trim().ToLowerInvariant();
        var bytes = file.Content;
        Guard.ThrowIf<ValidationAppException>(contentType != ProfilePicturePolicy.Jpeg && contentType != ProfilePicturePolicy.Png, AppErrorCodes.ProfilePictureInvalid);

        Guard.ThrowIf<ValidationAppException>(bytes.Length > ProfilePicturePolicy.MaximumBytes, AppErrorCodes.ProfilePictureInvalid);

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
