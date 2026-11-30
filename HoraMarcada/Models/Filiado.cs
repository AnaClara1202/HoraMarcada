using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models;

public class Filiado
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O sobrenome é obrigatório.")]
    [MaxLength(150)]
    public string Sobrenome { get; set; } = string.Empty;

    public DateTime DataNascimento { get; set; }

    [Required(ErrorMessage = "O CPF é obrigatório.")]
    [MaxLength(14)]
    public string CPF { get; set; } = string.Empty;

    [Required(ErrorMessage = "O responsável é obrigatório.")]
    [MaxLength(150)]
    public string Responsavel { get; set; } = string.Empty;

    public int PessoaId { get; set; }
    public Pessoa? Pessoa { get; set; }
}