using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Repositories;

public interface IClienteRepository
{
    Task<bool> EmailExisteAsync(string email);
    Task<Cliente?> BuscarPorEmailAsync(string email);
    Task AdicionarAsync(Cliente cliente);
}
