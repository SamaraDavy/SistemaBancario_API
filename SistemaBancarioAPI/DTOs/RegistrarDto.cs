using System.ComponentModel.DataAnnotations;
using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.DTOs;

public class RegistrarDto
{
    [Required, MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Senha { get; set; } = string.Empty;

    [EnumDataType(typeof(TipoConta))]
    public TipoConta TipoConta { get; set; }
}
