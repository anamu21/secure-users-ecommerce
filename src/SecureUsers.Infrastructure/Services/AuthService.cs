using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SecureUsers.Application.Dtos.Auth;
using SecureUsers.Application.Interfaces;
using SecureUsers.Domain.Entities;
using SecureUsers.Infrastructure.Persistence;
using SecureUsers.Infrastructure.Security;

namespace SecureUsers.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _db;
    private readonly IJwtTokenGenerator _jwt;
    private readonly JwtOptions _options;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        AppDbContext db,
        IJwtTokenGenerator jwt,
        IOptions<JwtOptions> options)
    {
        _userManager = userManager;
        _db = db;
        _jwt = jwt;
        _options = options.Value;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null)
            throw new InvalidOperationException("Credenciales inválidas.");

        var validPassword = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!validPassword)
            throw new InvalidOperationException("Credenciales inválidas.");

        if (user.Status != UserStatus.Active)
            throw new InvalidOperationException("El usuario no está activo.");

        var roles = await _userManager.GetRolesAsync(user);

        var access = _jwt.GenerateAccessToken(user, roles);
        var refreshValue = _jwt.GenerateRefreshToken();

        var refresh = new RefreshToken
        {
            Token = refreshValue,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(_options.RefreshTokenDays)
        };

        _db.RefreshTokens.Add(refresh);
        await _db.SaveChangesAsync();

        return new LoginResponseDto
        {
            AccessToken = access,
            RefreshToken = refreshValue,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_options.AccessTokenMinutes)
        };
    }

    public async Task<LoginResponseDto> RefreshAsync(string refreshToken)
    {
        var stored = await _db.RefreshTokens.FirstOrDefaultAsync(x => x.Token == refreshToken);

        if (stored == null || !stored.IsActive)
            throw new InvalidOperationException("Refresh token inválido.");

        var user = await _userManager.FindByIdAsync(stored.UserId);
        if (user == null)
            throw new InvalidOperationException("Usuario no encontrado.");

        var roles = await _userManager.GetRolesAsync(user);

        // Rotación simple de refresh token
        stored.RevokedAt = DateTime.UtcNow;

        var newRefresh = new RefreshToken
        {
            Token = _jwt.GenerateRefreshToken(),
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(_options.RefreshTokenDays)
        };

        _db.RefreshTokens.Add(newRefresh);

        var access = _jwt.GenerateAccessToken(user, roles);

        await _db.SaveChangesAsync();

        return new LoginResponseDto
        {
            AccessToken = access,
            RefreshToken = newRefresh.Token,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_options.AccessTokenMinutes)
        };
    }
}
