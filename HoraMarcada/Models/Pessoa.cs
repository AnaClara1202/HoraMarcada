using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HoraMarcada.Validation;

namespace HoraMarcada.Models;

public class Pessoa
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O sobrenome é obrigatório.")]
    [MaxLength(150)]
    public string Sobrenome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O CPF é obrigatório.")]
    [MaxLength(14)]
    [CpfValido(ErrorMessage = "Informe um CPF válido.")]
    public string CPF { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Data de nascimento")]
    public DateTime DataNascimento { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    [Display(Name = "Endereço")]
    public int? EnderecoId { get; set; }
    public Endereco? Endereco { get; set; }

    public ICollection<Contato> Contatos { get; set; } = new List<Contato>();
    public ICollection<Filiado> Filiados { get; set; } = new List<Filiado>();
    public ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();

    [NotMapped]
    public string NomeCompleto => $"{Nome} {Sobrenome}".Trim();
}
