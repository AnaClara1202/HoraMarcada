using System.ComponentModel.DataAnnotations;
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

    [Required(ErrorMessage = "O CPF é obrigatório.")]
    [MaxLength(14)]
    [CpfValido(ErrorMessage = "Informe um CPF válido.")]
    public string CPF { get; set; } = string.Empty;

    [Required(ErrorMessage = "O responsável é obrigatório.")]
    [MaxLength(150)]
    public string Responsavel { get; set; } = string.Empty;

    // Cliente responsável (chave estrangeira para Pessoa)
    [Display(Name = "Responsável")]
    public int PessoaId { get; set; }
    public Pessoa? Pessoa { get; set; }
}