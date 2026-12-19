using FreshCart.Common.Entities.Paging;

namespace FreshCart.Common.Entities.Auth;
public sealed class ManagedUserPageRecord : PagedRecord
{
    public Guid Id { get; set; }

    public bool HasProfilePicture { get; set; }

    public string Email { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string RoleNames { get; set; } = string.Empty;
}
