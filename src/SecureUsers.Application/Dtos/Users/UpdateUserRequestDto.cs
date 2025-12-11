using SecureUsers.Domain.Entities;

namespace SecureUsers.Application.Dtos.Users;

public class UpdateUserRequestDto
{
    public string? Name { get; set; }
    public string? Role { get; set; }
    public UserStatus? Status { get; set; }
}
