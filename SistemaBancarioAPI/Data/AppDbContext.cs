using SistemaBancarioAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace SistemaBancarioAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Conta> Contas => Set<Conta>();
    public DbSet<Transacao> Transacoes => Set<Transacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Email não pode repetir
        modelBuilder.Entity<Cliente>()
            .HasIndex(c => c.Email)
            .IsUnique();

        // 1 cliente tem 1 conta
        modelBuilder.Entity<Cliente>()
            .HasOne(c => c.Conta)
            .WithOne(c => c.Cliente)
            .HasForeignKey<Conta>(c => c.ClienteId);

        // 1 conta tem várias transações
        modelBuilder.Entity<Conta>()
            .HasMany(c => c.Transacoes)
            .WithOne(t => t.Conta)
            .HasForeignKey(t => t.ContaId);

        // Dinheiro com 2 casas decimais
        modelBuilder.Entity<Conta>().Property(c => c.Saldo).HasPrecision(18, 2);
        modelBuilder.Entity<Transacao>().Property(t => t.Valor).HasPrecision(18, 2);
        modelBuilder.Entity<Transacao>().Property(t => t.Taxa).HasPrecision(18, 2);
    }
}
