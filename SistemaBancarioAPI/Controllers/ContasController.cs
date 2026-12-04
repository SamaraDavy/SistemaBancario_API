using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SistemaBancarioAPI.Controllers;

[ApiController]
[Route("api/contas")]
[Authorize] // todos os endpoints abaixo exigem token JWT
public class ContasController : ControllerBase
{
    private readonly ContaService _contaService;

    public ContasController(ContaService contaService)
    {
        _contaService = contaService;
    }

    // O id do cliente vem do TOKEN, nunca da URL.
    // Por isso o cliente só consegue acessar a própria conta.
    private int ClienteId => int.Parse(User.FindFirst("clienteId")!.Value);

    [HttpGet("minha")]
    public async Task<IActionResult> MinhaConta()
    {
        try
        {
            return Ok(await _contaService.ObterContaAsync(ClienteId));
        }
        catch (RegraDeNegocioException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }

    // Atualiza nome e email do cliente autenticado.
    [HttpPut("minha")]
    public async Task<IActionResult> AtualizarMinhaConta(AtualizarClienteDto dto)
    {
        try
        {
            return Ok(await _contaService.AtualizarClienteAsync(ClienteId, dto));
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    // Exclui o cadastro, a conta e as transações do cliente autenticado.
    [HttpDelete("minha")]
    public async Task<IActionResult> ExcluirMinhaConta()
    {
        try
        {
            await _contaService.ExcluirMinhaContaAsync(ClienteId);
            return NoContent();
        }
        catch (RegraDeNegocioException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }

    [HttpPost("depositar")]
    public async Task<IActionResult> Depositar(ValorDto dto)
    {
        try
        {
            return Ok(await _contaService.DepositarAsync(ClienteId, dto.Valor));
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpPost("sacar")]
    public async Task<IActionResult> Sacar(ValorDto dto)
    {
        try
        {
            return Ok(await _contaService.SacarAsync(ClienteId, dto.Valor));
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpGet("extrato")]
    public async Task<IActionResult> Extrato()
    {
        try
        {
            return Ok(await _contaService.ListarExtratoAsync(ClienteId));
        }
        catch (RegraDeNegocioException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }
}
