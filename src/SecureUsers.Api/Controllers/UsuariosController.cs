using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureUsers.Application.Dtos.Users;
using SecureUsers.Application.Interfaces;

namespace SecureUsers.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly IUserService _users;

    public UsuariosController(IUserService users)
    {
        _users = users;
    }

    // HU Registro Comprador
    // POST /usuarios
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequestDto request)
    {
        await _users.RegisterCompradorAsync(request);
        return StatusCode(201, new { message = "Usuario creado con rol Comprador." });
    }

    // HU Admin panel - listar
    // GET /usuarios solo Admin
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<UserListItemDto>>> GetAll()
    {
        var result = await _users.GetAllAsync();
        return Ok(result);
    }

    // HU Admin panel - actualizar
    // PUT /usuarios/{id}
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateUserRequestDto request)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        await _users.UpdateAsync(id, currentUserId, request);
        return Ok(new { message = "Usuario actualizado." });
    }

    // HU Admin panel - eliminar
    // DELETE /usuarios/{id}
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        await _users.DeleteAsync(id, currentUserId);
        return Ok(new { message = "Usuario eliminado." });
    }
}
