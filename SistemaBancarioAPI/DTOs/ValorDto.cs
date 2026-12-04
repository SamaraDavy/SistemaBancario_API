using System.ComponentModel.DataAnnotations;

namespace SistemaBancarioAPI.DTOs;

public class ValorDto
{
    [Range(0.01, 1000000, ErrorMessage = "O valor deve ser maior que zero.")]
    public decimal Valor { get; set; }
}
