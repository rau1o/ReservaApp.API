
using Microsoft.AspNetCore.Mvc;
using ReservaApp.API.DTOs;
using ReservaApp.API.Services;

namespace ReservaApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var resultado = await authService.LoginAsync(request);
        if (resultado is null)
            return Unauthorized(new { error = "Credenciales incorrectas." });
        return Ok(resultado);
    }
}
