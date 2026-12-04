using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models
{
    // Unidade física da empresa (uma empresa pode ter várias).
    public class Estabelecimento
    {
        public int Id { get; set; }

        // Empresa dona do estabelecimento (lado da empresa)
        public int? EmpresaId { get; set; }
        public Empresa? Empresa { get; set; }

        [Required(ErrorMessage = "O nome do estabelecimento é obrigatório.")]
        [MaxLength(150)]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;

        public int? EnderecoId { get; set; }
        public Endereco? Endereco { get; set; }

        [Display(Name = "Ativo")]
        public bool Ativo { get; set; } = true;

        public ICollection<Contato> Contatos { get; set; } = new List<Contato>();
        public ICollection<Servico> Servicos { get; set; } = new List<Servico>();
        public ICollection<Profissional> Profissionais { get; set; } = new List<Profissional>();
        public ICollection<HorarioFuncionamento> Horarios { get; set; } = new List<HorarioFuncionamento>();
        public ICollection<Bloqueio> Bloqueios { get; set; } = new List<Bloqueio>();
    }
}
