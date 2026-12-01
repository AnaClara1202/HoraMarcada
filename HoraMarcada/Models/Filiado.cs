using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HoraMarcada.Validation;

namespace HoraMarcada.Models;

// Dependente do cliente (ex.: filho). Pertence a uma Pessoa.
public class Filiado
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O sobrenome é obrigatório.")]
    [MaxLength(150)]
    public string Sobrenome { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Data de nascimento")]
    public DateTime DataNascimento { get; set; }

    [MaxLength(14)]
    [CpfValido(ErrorMessage = "Informe um CPF válido.")]
    public string? CPF { get; set; }

    // Cliente responsável (chave estrangeira para Pessoa)
    [Display(Name = "Responsável")]
    public int PessoaId { get; set; }
    public Pessoa? Pessoa { get; set; }

    [NotMapped]
    [Display(Name = "Responsável")]
    public string NomeResponsavel => Pessoa?.NomeCompleto ?? string.Empty;
}
