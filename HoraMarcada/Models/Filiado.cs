using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models;

// Dependente do cliente (ex.: filho). Pertence a uma Pessoa.
public class Filiado
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(60)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o sobrenome.")]
    [StringLength(100)]
    public string Sobrenome { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Data de nascimento")]
    public DateTime DataNascimento { get; set; }

    // Opcional: criança pode não ter CPF
    [StringLength(14)]
    public string? CPF { get; set; }

    [StringLength(30)]
    public string? Parentesco { get; set; }   // ex.: Filho(a), Cônjuge

    // Cliente responsável (chave estrangeira para Pessoa)
    [Display(Name = "Responsável")]
    public int PessoaId { get; set; }
    public Pessoa? Pessoa { get; set; }
}