namespace SecureUsers.Application.Dtos.Users;

public class RegisterUserRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    // Opcional, pero útil para el Admin panel futuro
    public string? Name { get; set; }
}
