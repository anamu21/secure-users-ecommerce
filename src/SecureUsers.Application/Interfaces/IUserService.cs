using SecureUsers.Application.Dtos.Users;

namespace SecureUsers.Application.Interfaces;

public interface IUserService
{
    Task RegisterCompradorAsync(RegisterUserRequestDto request);
    Task<List<UserListItemDto>> GetAllAsync();
    Task UpdateAsync(string targetUserId, string currentUserId, UpdateUserRequestDto request);
    Task DeleteAsync(string targetUserId, string currentUserId);
}
