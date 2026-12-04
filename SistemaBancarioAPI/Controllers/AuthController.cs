using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace SistemaBancarioAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar(RegistrarDto dto)
    {
        try
        {
            await _authService.RegistrarAsync(dto);
            return StatusCode(201, new { mensagem = "Cliente e conta criados com sucesso." });
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        try
        {
            var token = await _authService.LoginAsync(dto);
            return Ok(new { token });
        }
        catch (RegraDeNegocioException ex)
        {
            return Unauthorized(new { erro = ex.Message });
        }
    }
}
