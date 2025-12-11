using Microsoft.AspNetCore.Identity;

namespace SecureUsers.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string Name { get; set; } = string.Empty;

    // Estado simple del usuario
    public UserStatus Status { get; set; } = UserStatus.Active;
}

public enum UserStatus
{
    Active = 1,
    Inactive = 2,
    Blocked = 3
}
