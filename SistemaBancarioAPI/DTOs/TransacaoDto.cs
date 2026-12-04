namespace SistemaBancarioAPI.DTOs;

public record TransacaoDto(int Id, string Tipo, decimal Valor, decimal Taxa, DateTime Data);
