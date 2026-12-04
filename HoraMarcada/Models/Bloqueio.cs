using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models
{
    // Feriados e folgas: período em que não se pode agendar.
    public class Bloqueio
    {
        public int Id { get; set; }

        [Display(Name = "Estabelecimento")]
        public int EstabelecimentoId { get; set; }
        public Estabelecimento? Estabelecimento { get; set; }

        // Vazio = bloqueia o estabelecimento inteiro (feriado).
        // Preenchido = só a agenda deste profissional (folga, férias).
        [Display(Name = "Profissional")]
        public int? ProfissionalId { get; set; }
        public Profissional? Profissional { get; set; }

        [Required(ErrorMessage = "Informe o início.")]
        [Display(Name = "Início")]
        public DateTime DataHoraInicio { get; set; } = HoraMarcada.Helpers.HorarioBrasil.Padrao.Hoje;

        [Required(ErrorMessage = "Informe o fim.")]
        [Display(Name = "Fim")]
        public DateTime DataHoraFim { get; set; } = HoraMarcada.Helpers.HorarioBrasil.Padrao.Hoje.AddDays(1).AddMinutes(-1);

        [MaxLength(200)]
        [Display(Name = "Motivo")]
        public string? Motivo { get; set; }
    }
}
