namespace SistemaBancarioAPI.Services;

// Erro usado quando uma regra do banco é violada (ex.: saldo insuficiente)
public class RegraDeNegocioException : Exception
{
    public RegraDeNegocioException(string mensagem) : base(mensagem) { }
}
