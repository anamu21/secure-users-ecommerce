using SecureUsers.Application.Dtos.Auth;

namespace SecureUsers.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
    Task<LoginResponseDto> RefreshAsync(string refreshToken);
}
