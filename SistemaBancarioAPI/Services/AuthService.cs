using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Models;
using SistemaBancarioAPI.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace SistemaBancarioAPI.Services;

public class AuthService
{
    private readonly IClienteRepository _clienteRepository;
    private readonly TokenService _tokenService;
    private readonly PasswordHasher<Cliente> _hasher = new();

    public AuthService(IClienteRepository clienteRepository, TokenService tokenService)
    {
        _clienteRepository = clienteRepository;
        _tokenService = tokenService;
    }

    public async Task RegistrarAsync(RegistrarDto dto)
    {
        var email = dto.Email.Trim().ToLower();

        if (await _clienteRepository.EmailExisteAsync(email))
            throw new RegraDeNegocioException("Este email já está cadastrado.");

        var cliente = new Cliente
        {
            Nome = dto.Nome,
            Email = email,
            // Ao criar o cliente, já criamos a conta dele com saldo zero
            Conta = new Conta { Tipo = dto.TipoConta, Saldo = 0 }
        };
        cliente.SenhaHash = _hasher.HashPassword(cliente, dto.Senha);

        try
        {
            await _clienteRepository.AdicionarAsync(cliente);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is MySqlConnector.MySqlException { ErrorCode: MySqlConnector.MySqlErrorCode.DuplicateKeyEntry })
        {
            // Duas requisições ao mesmo tempo podem passar pela checagem acima;
            // o índice único do banco é a garantia final.
            throw new RegraDeNegocioException("Este email já está cadastrado.");
        }
    }

    public async Task<string> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLower();
        var cliente = await _clienteRepository.BuscarPorEmailAsync(email);

        if (cliente == null ||
            _hasher.VerifyHashedPassword(cliente, cliente.SenhaHash, dto.Senha) == PasswordVerificationResult.Failed)
        {
            throw new RegraDeNegocioException("Email ou senha inválidos.");
        }

        return _tokenService.GerarToken(cliente);
    }
}
