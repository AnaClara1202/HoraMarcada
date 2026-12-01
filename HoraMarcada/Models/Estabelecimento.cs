using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models;

// Unidade física da empresa (uma empresa pode ter várias).
public class Estabelecimento
{
    public int Id { get; set; }

    public int EmpresaId { get; set; }
    public Empresa? Empresa { get; set; }

    [Required(ErrorMessage = "Informe o nome do estabelecimento.")]
    [MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    public int EnderecoId { get; set; }
    public Endereco? Endereco { get; set; }

    public bool Ativo { get; set; } = true;

    public ICollection<Servico> Servicos { get; set; } = new List<Servico>();
    public ICollection<HorarioFuncionamento> Horarios { get; set; } = new List<HorarioFuncionamento>();
    public ICollection<Bloqueio> Bloqueios { get; set; } = new List<Bloqueio>();
}
