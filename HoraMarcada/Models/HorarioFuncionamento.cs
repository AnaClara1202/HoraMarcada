using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models
{
    public class HorarioFuncionamento
    {
        public int Id { get; set; }

        public int EstabelecimentoId { get; set; }
        public Estabelecimento? Estabelecimento { get; set; }

        [Display(Name = "Dia da semana")]
        public DayOfWeek DiaSemana { get; set; } = DayOfWeek.Monday;

        [Required(ErrorMessage = "Informe a hora de abertura.")]
        [DataType(DataType.Time)]
        [Display(Name = "Abertura")]
        public TimeSpan HoraAbertura { get; set; } = new(8, 0, 0);

        [Required(ErrorMessage = "Informe a hora de fechamento.")]
        [DataType(DataType.Time)]
        [Display(Name = "Fechamento")]
        public TimeSpan HoraFechamento { get; set; } = new(18, 0, 0);
    }
}
