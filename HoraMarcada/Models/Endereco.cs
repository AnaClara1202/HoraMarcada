using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models;

public class Endereco
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o CEP.")]
    [StringLength(9)]
    public string Cep { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a rua.")]
    [StringLength(150)]
    public string Logradouro { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o número.")]
    [StringLength(10)]
    public string Numero { get; set; } = string.Empty;

    [StringLength(60)]
    public string? Complemento { get; set; }

    [Required(ErrorMessage = "Informe o bairro.")]
    [StringLength(80)]
    public string Bairro { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a cidade.")]
    [StringLength(80)]
    public string Cidade { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a UF.")]
    [StringLength(2, MinimumLength = 2)]
    public string Uf { get; set; } = string.Empty;
}