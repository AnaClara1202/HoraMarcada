using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models;

// Período em que o estabelecimento não atende (feriado, folga, manutenção...).
public class Bloqueio
{
    public int Id { get; set; }

    [Display(Name = "Estabelecimento")]
    public int EstabelecimentoId { get; set; }
    public Estabelecimento? Estabelecimento { get; set; }

    [Required(ErrorMessage = "Informe o início.")]
    [Display(Name = "Início")]
    public DateTime Inicio { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Informe o fim.")]
    [Display(Name = "Fim")]
    public DateTime Fim { get; set; } = DateTime.Today.AddDays(1).AddMinutes(-1);

    [Required(ErrorMessage = "Informe o motivo.")]
    [MaxLength(150)]
    public string Motivo { get; set; } = string.Empty;
}
