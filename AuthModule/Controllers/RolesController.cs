using AuthModule.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using AuthModule.Dtos;
using AuthModule.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace AuthModule.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;

    public RolesController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    // GET: api/roles
    [HttpGet]
    public async Task<IActionResult> GetAllRoles()
    {
        var roles = await _roleService.GetAllRolesAsync();
        return Ok(roles);
    }

    // GET: api/roles/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetRoleById(int id)
    {
        var role = await _roleService.GetRoleByIdAsync(id);
        if (role == null)
            return NotFound(new { message = "Rol no encontrado." });

        return Ok(role);
    }

    // POST: api/roles
    [HttpPost]
    public async Task<IActionResult> CreateRole([FromBody] RoleCreateDto dto)
    {
        var success = await _roleService.CreateRoleAsync(dto);
        if (!success)
            return BadRequest(new { message = "Ocurrió un error al crear el rol en la base de datos." });

        return Ok(new { message = "Rol creado exitosamente." });
    }

    // PUT: api/roles/5
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateRole(int id, [FromBody] RoleUpdateDto dto)
    {
        // Validación de seguridad para que no intenten modificar un ID distinto
        if (id != dto.Id)
            return BadRequest(new { message = "El ID de la ruta no coincide con el ID del cuerpo de la petición." });

        var success = await _roleService.UpdateRoleAsync(dto);
        if (!success)
            return BadRequest(new { message = "Ocurrió un error al actualizar el rol o el rol no existe." });

        return Ok(new { message = "Rol actualizado exitosamente." });
    }

    // DELETE: api/roles/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRole(int id)
    {
        var success = await _roleService.DeleteRoleAsync(id);
        if (!success)
            return BadRequest(new { message = "Ocurrió un error al eliminar el rol o el rol no existe." });

        return Ok(new { message = "Rol eliminado exitosamente." });
    }

    // --- ENDPOINTS PARA ASIGNACIONES ---

    // POST: api/roles/assign
    [HttpPost("assign")]
    public async Task<IActionResult> AssignRoleToUser([FromBody] AssignRoleDto dto)
    {
        var success = await _roleService.AssignRoleToUserAsync(dto);
        if (!success)
            return BadRequest(new { message = "Error al asignar el rol al usuario." });

        return Ok(new { message = "Rol asignado exitosamente al usuario en la sucursal indicada." });
    }

    // DELETE
    [HttpDelete("remove")]
    public async Task<IActionResult> RemoveRoleFromUser([FromQuery] int userId, [FromQuery] int rolId, [FromQuery] int branchId)
    {
        var success = await _roleService.RemoveRoleFromUserAsync(userId, rolId, branchId);
        if (!success)
            return BadRequest(new { message = "No se pudo remover el rol. Verifique que la asignación exista." });

        return Ok(new { message = "Rol removido exitosamente del usuario." });
    }
}
