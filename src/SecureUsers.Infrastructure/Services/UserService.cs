using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SecureUsers.Application.Dtos.Users;
using SecureUsers.Application.Interfaces;
using SecureUsers.Domain.Entities;
using SecureUsers.Infrastructure.Persistence;

namespace SecureUsers.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly AppDbContext _db;

    public UserService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        AppDbContext db)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _db = db;
    }

    public async Task RegisterCompradorAsync(RegisterUserRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            throw new ArgumentException("Email y password son obligatorios.");

        var existing = await _userManager.FindByEmailAsync(request.Email);
        if (existing != null)
            throw new InvalidOperationException("El email ya está registrado.");

        var user = new ApplicationUser
        {
            Email = request.Email,
            UserName = request.Email,
            Name = request.Name ?? string.Empty,
            Status = UserStatus.Active
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" | ", result.Errors.Select(e => e.Description)));

        // Asignar rol Comprador automáticamente
        const string compradorRole = "Comprador";

        if (!await _roleManager.RoleExistsAsync(compradorRole))
            await _roleManager.CreateAsync(new IdentityRole(compradorRole));

        await _userManager.AddToRoleAsync(user, compradorRole);
    }

    public async Task<List<UserListItemDto>> GetAllAsync()
    {
        var users = await _userManager.Users.AsNoTracking().ToListAsync();

        var list = new List<UserListItemDto>();

        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            list.Add(new UserListItemDto
            {
                Id = u.Id,
                Email = u.Email ?? "",
                Name = u.Name,
                Role = roles.FirstOrDefault() ?? "SinRol",
                Status = u.Status
            });
        }

        return list;
    }

    public async Task UpdateAsync(string targetUserId, string currentUserId, UpdateUserRequestDto request)
    {
        var target = await _userManager.FindByIdAsync(targetUserId)
                     ?? throw new InvalidOperationException("Usuario no encontrado.");

        var current = await _userManager.FindByIdAsync(currentUserId)
                      ?? throw new InvalidOperationException("Usuario actual no encontrado.");

        // Condición del criterio: Admin no puede cambiar su propio rol
        if (!string.IsNullOrWhiteSpace(request.Role) && target.Id == current.Id)
            throw new InvalidOperationException("No puedes cambiar tu propio rol.");

        if (!string.IsNullOrWhiteSpace(request.Name))
            target.Name = request.Name;

        if (request.Status.HasValue)
            target.Status = request.Status.Value;

        if (!string.IsNullOrWhiteSpace(request.Role))
        {
            var newRole = request.Role.Trim();

            if (!await _roleManager.RoleExistsAsync(newRole))
                await _roleManager.CreateAsync(new IdentityRole(newRole));

            var currentRoles = await _userManager.GetRolesAsync(target);
            if (currentRoles.Any())
                await _userManager.RemoveFromRolesAsync(target, currentRoles);

            await _userManager.AddToRoleAsync(target, newRole);
        }

        var result = await _userManager.UpdateAsync(target);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" | ", result.Errors.Select(e => e.Description)));
    }

    public async Task DeleteAsync(string targetUserId, string currentUserId)
    {
        var target = await _userManager.FindByIdAsync(targetUserId)
                     ?? throw new InvalidOperationException("Usuario no encontrado.");

        var roles = await _userManager.GetRolesAsync(target);

        // Condición del criterio: no permitir eliminar a otro Administrador
        if (roles.Contains("Admin"))
            throw new InvalidOperationException("No puedes eliminar a un Administrador.");

        var result = await _userManager.DeleteAsync(target);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" | ", result.Errors.Select(e => e.Description)));
    }
}
