using AuthModule.Dtos;
using AuthModule.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AuthModule.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserForRegisterDto userForRegisterDto)
    {
        var isRegistered = await _authService.RegisterUser(userForRegisterDto);

        if (!isRegistered)
        {
            return BadRequest(new { message = "No se pudo registrar el usuario. Verifica los datos enviados." });
        }

        return Ok(new { message = "¡Usuario registrado exitosamente!" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserForLoginDto userForLoginDto)
    {
        var user = await _authService.ValidateUserCredentials(userForLoginDto.UsernameOrEmail, userForLoginDto.Password);

        if (user == null)
        {
            return Unauthorized(new { message = "Usuario o contraseña incorrectos." });
        }

        var authenticationData = await _authService.GenerateAuthenticationToken(user, userForLoginDto.TenantId);

        return Ok(authenticationData);
    }
}