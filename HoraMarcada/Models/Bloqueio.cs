using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models
{
    // Feriados e folgas: período em que não se pode agendar.
    public class Bloqueio
    {
        public int Id { get; set; }

        public int EstabelecimentoId { get; set; }
        public Estabelecimento? Estabelecimento { get; set; }

        [Required(ErrorMessage = "Informe o início.")]
        [Display(Name = "Início")]
        public DateTime DataHoraInicio { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Informe o fim.")]
        [Display(Name = "Fim")]
        public DateTime DataHoraFim { get; set; } = DateTime.Today.AddDays(1).AddMinutes(-1);

        [MaxLength(200)]
        [Display(Name = "Motivo")]
        public string? Motivo { get; set; }
    }
}
