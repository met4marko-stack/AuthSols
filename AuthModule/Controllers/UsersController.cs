using AuthModule.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AuthModule.Dtos.Pagination;
using AuthModule.Dtos;

namespace AuthModule.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] 
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers([FromQuery] PaginationParamsDto paginationParams)
    {
        var response = await _userService.GetAllUsersAsync(paginationParams);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUser(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null) return NotFound(new { message = "Usuario no encontrado" });
        return Ok(user);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UserUpdateDto updateDto)
    {
        if (id != updateDto.Id) 
            return BadRequest(new { message = "El ID de la ruta no coincide con el ID del cuerpo de la petición." });

        var result = await _userService.UpdateUserAsync(updateDto);
        
        if (!result) 
            return NotFound(new { message = "Usuario no encontrado o ocurrió un error al actualizar." });
            
        return Ok(new { message = "Perfil actualizado correctamente." });
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ChangeUserStatus(int id, [FromBody] ChangeUserStatusDto statusDto)
    {
        if (id != statusDto.Id) 
            return BadRequest(new { message = "El ID de la ruta no coincide con el ID del cuerpo de la petición." });

        var result = await _userService.ChangeUserStatusAsync(id, statusDto.Status);
        
        if (!result) 
            return NotFound(new { message = "Usuario no encontrado o ocurrió un error al actualizar el estado." });
            
        return Ok(new { message = "Estado del usuario actualizado correctamente." });
    }
}