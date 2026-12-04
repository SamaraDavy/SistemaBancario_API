using SistemaBancarioAPI.Data;
using SistemaBancarioAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace SistemaBancarioAPI.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _context;

    public ClienteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> EmailExisteAsync(string email)
    {
        return await _context.Clientes.AnyAsync(c => c.Email == email);
    }

    public async Task<Cliente?> BuscarPorEmailAsync(string email)
    {
        return await _context.Clientes.FirstOrDefaultAsync(c => c.Email == email);
    }

    public async Task AdicionarAsync(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
    }
}
