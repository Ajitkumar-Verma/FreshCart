namespace FreshCart.Common.Responses.Get.Auth;
public sealed class ManagedUserResponse
{
    public Guid Id { get; set; }

    public bool HasProfilePicture { get; set; }

    public string Email { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public IReadOnlyList<string> Roles { get; set; } = Array.Empty<string>();
}
