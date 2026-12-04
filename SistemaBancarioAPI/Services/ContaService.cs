using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Models;
using SistemaBancarioAPI.Repositories;

namespace SistemaBancarioAPI.Services;

public class ContaService
{
    private readonly IContaRepository _contaRepository;

    public ContaService(IContaRepository contaRepository)
    {
        _contaRepository = contaRepository;
    }

    public async Task<ContaDto> ObterContaAsync(int clienteId)
    {
        var conta = await BuscarContaAsync(clienteId);
        return new ContaDto(conta.Id, conta.Cliente!.Nome, conta.Tipo.ToString(), conta.Saldo);
    }

    public async Task<ContaDto> AtualizarClienteAsync(int clienteId, AtualizarClienteDto dto)
    {
        var conta = await BuscarContaAsync(clienteId);
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _contaRepository.EmailExisteParaOutroClienteAsync(email, clienteId))
            throw new RegraDeNegocioException("Este email já está cadastrado para outro cliente.");

        conta.Cliente!.Nome = dto.Nome.Trim();
        conta.Cliente.Email = email;
        await _contaRepository.SalvarAsync();

        return new ContaDto(conta.Id, conta.Cliente.Nome, conta.Tipo.ToString(), conta.Saldo);
    }

    public async Task ExcluirMinhaContaAsync(int clienteId)
    {
        // A exclusão remove o cliente, sua conta e o histórico de transações.
        await BuscarContaAsync(clienteId);
        await _contaRepository.ExcluirClienteAsync(clienteId);
    }

    public async Task<ContaDto> DepositarAsync(int clienteId, decimal valor)
    {
        var conta = await BuscarContaAsync(clienteId);

        conta.Saldo += valor;

        _contaRepository.AdicionarTransacao(new Transacao
        {
            ContaId = conta.Id,
            Tipo = TipoTransacao.Deposito,
            Valor = valor,
            Taxa = 0
        });
        await _contaRepository.SalvarAsync();

        return new ContaDto(conta.Id, conta.Cliente!.Nome, conta.Tipo.ToString(), conta.Saldo);
    }

    public async Task<ContaDto> SacarAsync(int clienteId, decimal valor)
    {
        var conta = await BuscarContaAsync(clienteId);

        var taxa = CalcularTaxa(conta.Tipo, valor);
        var total = valor + taxa;

        // Regra: só saca se tiver saldo (valor + taxa)
        if (conta.Saldo < total)
            throw new RegraDeNegocioException($"Saldo insuficiente. Você precisa de {total:N2} (saque + taxa de {taxa:N2}).");

        conta.Saldo -= total;

        _contaRepository.AdicionarTransacao(new Transacao
        {
            ContaId = conta.Id,
            Tipo = TipoTransacao.Saque,
            Valor = valor,
            Taxa = taxa
        });
        await _contaRepository.SalvarAsync();

        return new ContaDto(conta.Id, conta.Cliente!.Nome, conta.Tipo.ToString(), conta.Saldo);
    }

    public async Task<List<TransacaoDto>> ListarExtratoAsync(int clienteId)
    {
        var conta = await BuscarContaAsync(clienteId);
        var transacoes = await _contaRepository.ListarTransacoesAsync(conta.Id);

        return transacoes
            .Select(t => new TransacaoDto(t.Id, t.Tipo.ToString(), t.Valor, t.Taxa, t.Data))
            .ToList();
    }

    // Taxa de saque por tipo de conta
    private static decimal CalcularTaxa(TipoConta tipo, decimal valor)
    {
        return tipo switch
        {
            TipoConta.Corrente => 2.50m,                           // taxa fixa
            TipoConta.Poupanca => 0m,                              // sem taxa
            TipoConta.Empresarial => Math.Round(valor * 0.01m, 2), // 1% do valor
            _ => 0m
        };
    }

    private async Task<Conta> BuscarContaAsync(int clienteId)
    {
        var conta = await _contaRepository.BuscarPorClienteIdAsync(clienteId);
        if (conta == null)
            throw new RegraDeNegocioException("Conta não encontrada.");
        return conta;
    }
}
