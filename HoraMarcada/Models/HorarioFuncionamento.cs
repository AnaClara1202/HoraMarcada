using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models
{
    public class HorarioFuncionamento
    {
        public int Id { get; set; }

        [Display(Name = "Estabelecimento")]
        public int EstabelecimentoId { get; set; }
        public Estabelecimento? Estabelecimento { get; set; }

        // Vazio = horário geral do estabelecimento.
        // Preenchido = horário só deste profissional (o profissional que tem horário
        // próprio passa a seguir só os dele, e não mais o do estabelecimento).
        [Display(Name = "Profissional")]
        public int? ProfissionalId { get; set; }
        public Profissional? Profissional { get; set; }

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
