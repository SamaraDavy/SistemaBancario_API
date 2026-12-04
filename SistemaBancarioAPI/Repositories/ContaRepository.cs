using SistemaBancarioAPI.Data;
using SistemaBancarioAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace SistemaBancarioAPI.Repositories;

public class ContaRepository : IContaRepository
{
    private readonly AppDbContext _context;

    public ContaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Conta?> BuscarPorClienteIdAsync(int clienteId)
    {
        return await _context.Contas
            .Include(c => c.Cliente)
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId);
    }

    public async Task<bool> EmailExisteParaOutroClienteAsync(string email, int clienteId)
    {
        return await _context.Clientes.AnyAsync(c => c.Email == email && c.Id != clienteId);
    }

    public async Task ExcluirClienteAsync(int clienteId)
    {
        var cliente = await _context.Clientes
            .Include(c => c.Conta)
                .ThenInclude(c => c!.Transacoes)
            .FirstOrDefaultAsync(c => c.Id == clienteId);

        if (cliente == null)
            return;

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Transacao>> ListarTransacoesAsync(int contaId)
    {
        return await _context.Transacoes
            .Where(t => t.ContaId == contaId)
            .OrderByDescending(t => t.Data)
            .ToListAsync();
    }

    public void AdicionarTransacao(Transacao transacao)
    {
        _context.Transacoes.Add(transacao);
    }

    // Salva saldo + transação juntos, na mesma operação
    public async Task SalvarAsync()
    {
        await _context.SaveChangesAsync();
    }
}
