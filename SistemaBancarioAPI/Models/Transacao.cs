namespace SistemaBancarioAPI.Models;

public class Transacao
{
    public int Id { get; set; }
    public TipoTransacao Tipo { get; set; }
    public decimal Valor { get; set; }
    public decimal Taxa { get; set; }
    public DateTime Data { get; set; } = DateTime.UtcNow;

    public int ContaId { get; set; }
    public Conta? Conta { get; set; }
}
