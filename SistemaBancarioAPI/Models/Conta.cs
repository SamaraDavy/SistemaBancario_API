namespace SistemaBancarioAPI.Models;

public class Conta
{
    public int Id { get; set; }
    public TipoConta Tipo { get; set; }
    public decimal Saldo { get; set; }

    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public List<Transacao> Transacoes { get; set; } = new();
}
