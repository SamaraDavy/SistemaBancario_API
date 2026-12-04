using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Repositories;

public interface IContaRepository
{
    Task<Conta?> BuscarPorClienteIdAsync(int clienteId);
    Task<bool> EmailExisteParaOutroClienteAsync(string email, int clienteId);
    Task ExcluirClienteAsync(int clienteId);
    Task<List<Transacao>> ListarTransacoesAsync(int contaId);
    void AdicionarTransacao(Transacao transacao);
    Task SalvarAsync();
}
