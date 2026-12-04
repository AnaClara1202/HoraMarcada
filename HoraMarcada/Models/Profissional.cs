using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models
{
    // Quem atende no estabelecimento (barbeiro, manicure, dentista...).
    public class Profissional
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do profissional é obrigatório.")]
        [MaxLength(150)]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(100)]
        [Display(Name = "Especialidade")]
        public string? Especialidade { get; set; }

        [Display(Name = "Ativo")]
        public bool Ativo { get; set; } = true;

        [Display(Name = "Estabelecimento")]
        public int EstabelecimentoId { get; set; }
        public Estabelecimento? Estabelecimento { get; set; }

        // Horários próprios do profissional. Sem nenhum, ele segue o horário do estabelecimento.
        public ICollection<HorarioFuncionamento> Horarios { get; set; } = new List<HorarioFuncionamento>();
    }
}
