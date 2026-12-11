namespace FreshCart.Common.Responses.Get.Auth;
public sealed class UserDeletionResponse
{
    public UserDeletionResponse(Guid userId, bool isDeleted)
    {
        UserId = userId;
        IsDeleted = isDeleted;
    }

    public Guid UserId { get; set; }

    public bool IsDeleted { get; set; }
}
