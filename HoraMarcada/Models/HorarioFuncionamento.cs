using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models;

// Horário em que o estabelecimento atende em cada dia da semana.
public class HorarioFuncionamento
{
    public int Id { get; set; }

    [Display(Name = "Estabelecimento")]
    public int EstabelecimentoId { get; set; }
    public Estabelecimento? Estabelecimento { get; set; }

    [Display(Name = "Dia da semana")]
    public DayOfWeek DiaSemana { get; set; } = DayOfWeek.Monday;

    [Required(ErrorMessage = "Informe a hora de início.")]
    [DataType(DataType.Time)]
    [Display(Name = "Início")]
    public TimeSpan HoraInicio { get; set; } = new(8, 0, 0);

    [Required(ErrorMessage = "Informe a hora de fim.")]
    [DataType(DataType.Time)]
    [Display(Name = "Fim")]
    public TimeSpan HoraFim { get; set; } = new(18, 0, 0);
}
